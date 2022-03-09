using Appccelerate.StateMachine;
using Appccelerate.StateMachine.AsyncMachine;
using ProfiConfig.Events;
using ProfiConfig.Services;
using ProfiConfig.Provider;
using System;
using System.Diagnostics;
using ProfiConfig.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.StateMachine
{
    public class ConfigStateMachine : IConfigStateMachine
    {
        public enum ConfigMode
        {
            EraseFlash,
            FullInit,
        }

        public enum State
        {
            Idle,

            Running,
            WaitForStart,
            DownloadFile,
            TransmitConfiguration,
            PrepareControlFile,

            WaitForTps1,
            ProcessEraseFlash,
            ProcessStarter,
            ProcessConfiguration,
            ProcessUpdater,
            ProcessTarget,
        }

        public enum Event
        {
            // From Application
            ModeSelected,
            ForceStart,
            UserAbort,

            // Internal
            Finished,
            Error,

            // From Tps1UartParser
            Tps1EnteredBootloader,
            Tps1ExpectsConfiguration,
            Tps1ExpectsUpdaterImage,
            Tps1ExpectsTargetImage,
            Tps1SuccessfulConfiguration,
        }

        public enum ConfigError
        {
            TimeoutTps1,
            // DownloadFile
            Download_Timeout,
            Download_NoProgress,
            Download_Unspecified,
            // TransmitConfiguration
            TransmitConfig_Timeout,
            TransmitConfig_Tps1Unreachable,
            TransmitConfig_FsProg,
            TransmitConfig_Unspecified,
            // PrepareControlFile
            PrepareControlFile_Unspecified
        }

        public ConfigMode Mode { get; set; }

        private AsyncActiveStateMachine<State, Event> _sm;

        private Tps1BootLoaderFile _file;
        private Tps1UpdaterSelector _selector;
        private int _timeout;

        private CancellationTokenSource _abortCts;
        private CancellationTokenSource _timeoutTps1Cts;

        private ITps1UartParser _tps1UartParser;
        private ITps1BootLoaderService _tps1BootLoaderService;
        private ITps1ConfigService _tps1ConfigService;
        private ITps1UpdaterService _tps1UpdaterService;
        private IReportingService _reportingService;

        public ConfigStateMachine(ITps1UartParser tps1UartParser,
                                  ITps1BootLoaderService tps1BootLoaderService,
                                  ITps1ConfigService tps1ConfigService,
                                  ITps1UpdaterService tps1UpdaterService,
                                  IReportingService reportingService)
        {
            _tps1UartParser = tps1UartParser;
            _tps1BootLoaderService = tps1BootLoaderService;
            _tps1ConfigService = tps1ConfigService;
            _tps1UpdaterService = tps1UpdaterService;
            _reportingService = reportingService;

            BuildStateMachine();
            
            SetUpTps1ParserEvents();

            SetUpEventAggregrator();
            SetUpDebugInfo();

            EventAggregator.Instance.Subscribe<SerialClosedEvent>(_ => UserAbort());

            _sm.Start();
        }

        public void ModeSelected() => _sm.Fire(Event.ModeSelected);
        public void ForceStart() => _sm.Fire(Event.ForceStart);



        private void SetUpTps1ParserEvents()
        {
            _tps1UartParser.EventFound += (_, _) =>
            {
                switch (_tps1UartParser.Result)
                {
                    case Tps1UartParser.ParsingResult.None:
                        throw new ReachedUnreachableCodeException();
                    case Tps1UartParser.ParsingResult.Tps1EnteredBootloader:
                        _sm.Fire(Event.Tps1EnteredBootloader);
                        break;
                    case Tps1UartParser.ParsingResult.Tps1DownloadProgresses:
                        throw new ReachedUnreachableCodeException();
                    case Tps1UartParser.ParsingResult.Tps1ExpectsConfiguration:
                        _sm.Fire(Event.Tps1ExpectsConfiguration);
                        break;
                    case Tps1UartParser.ParsingResult.Tps1ExpectsUpdaterImage:
                        _sm.Fire(Event.Tps1ExpectsUpdaterImage);
                        break;
                    case Tps1UartParser.ParsingResult.Tps1ExpectsTargetImage:
                        _sm.Fire(Event.Tps1ExpectsTargetImage);
                        break;
                    case Tps1UartParser.ParsingResult.Tps1SuccessfulConfiguration:
                        _sm.Fire(Event.Tps1SuccessfulConfiguration);
                        break;
                    default:
                        throw new ReachedUnreachableCodeException();
                }
            };
        }

        private void BuildStateMachine()
        {
            var builder = new StateMachineDefinitionBuilder<State, Event>();
            SetUpStateHierarchy(builder);
            SetUpStateBehavior(builder);
            _sm = builder.Build().CreateActiveStateMachine();
        }

        private void SetUpStateHierarchy(StateMachineDefinitionBuilder<State, Event> builder)
        {
            builder.WithInitialState(State.Idle);

            builder
                .DefineHierarchyOn(State.Running)
                .WithHistoryType(HistoryType.None)
                .WithInitialSubState(State.WaitForStart)
                .WithSubState(State.DownloadFile)
                .WithSubState(State.TransmitConfiguration)
                .WithSubState(State.PrepareControlFile)
                .WithSubState(State.WaitForTps1);

            builder
                .DefineHierarchyOn(State.WaitForTps1)
                .WithHistoryType(HistoryType.None)
                .WithInitialSubState(State.ProcessEraseFlash)
                .WithSubState(State.ProcessStarter)
                .WithSubState(State.ProcessConfiguration)
                .WithSubState(State.ProcessUpdater)
                .WithSubState(State.ProcessTarget);
        }

        private void SetUpStateBehavior(StateMachineDefinitionBuilder<State, Event> builder)
        {
            builder
                .In(State.Idle)
                .On(Event.ModeSelected)
                .Goto(State.WaitForStart);

            builder
                .In(State.Running)
                .ExecuteOnEntry(EnableUserAbort)
                .ExecuteOnExit(DisableDisableAbort)
                .ExecuteOnExit(_tps1UpdaterService.DeleteControlFile)
                .On(Event.Error).Goto(State.Idle)
                .On(Event.UserAbort).Goto(State.Idle);

            builder
                .In(State.WaitForTps1)
                .ExecuteOnEntry(() => StartTimeoutTps1Task(_timeout))
                .ExecuteOnExit(() => StopTimeoutTps1Task());

            builder
                .In(State.WaitForStart)
                .ExecuteOnExit(() => _file = Tps1BootLoaderFile.EraseFlash)
                .On(Event.ForceStart).Goto(State.DownloadFile)
                .On(Event.Tps1EnteredBootloader).Goto(State.DownloadFile);

            builder
                .In(State.DownloadFile)
                .ExecuteOnEntry(() => DownloadAsync(_file))
                .ExecuteOnExit(() => _timeout = 15000)
                .On(Event.Finished)
                .If(() => _file == Tps1BootLoaderFile.EraseFlash).Goto(State.ProcessEraseFlash)
                .If(() => _file == Tps1BootLoaderFile.Starter).Goto(State.ProcessStarter);

            builder
                .In(State.TransmitConfiguration)
                .ExecuteOnEntry(() => TransmitConifgurationAsync())
                .ExecuteOnExit(() => _timeout = 15000)
                .On(Event.Finished).Goto(State.ProcessConfiguration);

            builder
                .In(State.PrepareControlFile)
                .ExecuteOnEntry(() => PrepareControlFileAsync(_selector))
                .ExecuteOnExit(() => _timeout = 30000)
                .On(Event.Finished)
                .If(() => _selector == Tps1UpdaterSelector.Updater).Goto(State.ProcessUpdater)
                .If(() => _selector == Tps1UpdaterSelector.Target).Goto(State.ProcessTarget);

            builder
                .In(State.ProcessEraseFlash)
                .ExecuteOnExit(() => _file = Tps1BootLoaderFile.Starter)
                .On(Event.Tps1EnteredBootloader)
                .If(() => Mode == ConfigMode.EraseFlash).Goto(State.Idle)
                .If(() => Mode == ConfigMode.FullInit).Goto(State.DownloadFile);

            builder
                .In(State.ProcessStarter)
                .On(Event.Tps1ExpectsConfiguration).Goto(State.TransmitConfiguration);

            builder
                .In(State.ProcessConfiguration)
                .ExecuteOnExit(() => _selector = Tps1UpdaterSelector.Updater)
                .On(Event.Tps1ExpectsUpdaterImage).Goto(State.PrepareControlFile);

            builder
                .In(State.ProcessUpdater)
                .ExecuteOnExit(() => _selector = Tps1UpdaterSelector.Target)
                .On(Event.Tps1ExpectsTargetImage).Goto(State.PrepareControlFile);

            builder
                .In(State.ProcessTarget)
                .On(Event.Tps1SuccessfulConfiguration).Goto(State.Idle);
        }

        public void UserAbort()
        {
            _abortCts?.Cancel();
            _sm.Fire(Event.UserAbort);
        }

        private void EnableUserAbort()
        {
            _abortCts = new CancellationTokenSource();
        }

        private void DisableDisableAbort()
        {
            _abortCts?.Dispose();
            _abortCts = null;
        }

        private void SetUpEventAggregrator()
        {
            _sm.TransitionCompleted += (_, ea) => {
                if(ea.StateId != ea.NewStateId)
                {
                    EventAggregator.Instance.Publish(new LeaveStateEvent(ea.StateId));
                    EventAggregator.Instance.Publish(new EnterStateEvent(ea.NewStateId));
                }
            }; 
        }

        private void SetUpDebugInfo()
        {
            _sm.TransitionExceptionThrown += (_, ea) => Debug.Assert(false, $"TransitionExceptionThrown: {ea.Exception.Message}" +
                                                                            $"This is a bug! No exception should reach the state machine.");

            _sm.TransitionDeclined += (_, ea) => Debug.WriteLine($"TransitionDeclined: State {ea.StateId} does not handle {ea.EventId}!");
            _sm.TransitionBegin += (_, ea) => Debug.WriteLine($"TransitionBegin: {ea.StateId} / {ea.EventId}");
            _sm.TransitionCompleted += (_, ea) => Debug.WriteLine($"TransitionCompleted: From {ea.StateId} on {ea.EventId} to {ea.NewStateId}.");
        }

        private void StartTimeoutTps1Task(int timeout)
        {
            _ = ErrorTimeoutTps1AfterAsync(timeout);
        }

        private void StopTimeoutTps1Task()
        {
            _timeoutTps1Cts?.Cancel();
        }

        private async Task ErrorTimeoutTps1AfterAsync(int timeout)
        {
            try
            {
                _timeoutTps1Cts = new CancellationTokenSource();
                await Task.Delay(timeout, _timeoutTps1Cts.Token);
                await _sm.Fire(Event.Error, ConfigError.TimeoutTps1);
            }
            catch (TaskCanceledException)
            {
                Debug.WriteLine("Timeout task canceled!");
            }
            finally
            {
                _timeoutTps1Cts.Dispose();
                _timeoutTps1Cts = null;
            }
        }

        private async Task DownloadAsync(Tps1BootLoaderFile file)
        {
            try
            {
                await _tps1BootLoaderService.PerformMotorolaSrecFileDownloadAsync(1000, _abortCts.Token);
                await Task.Delay(500, _abortCts.Token);
                await _tps1BootLoaderService.DownloadFileAsync(file, 30000, _abortCts.Token, null);
                await Task.Delay(500, _abortCts.Token);
                await _tps1BootLoaderService.StartDownloadedProgramAsync(1000, _abortCts.Token);
                await _sm.Fire(Event.Finished);
            }
            catch (OperationCanceledException)
            {
                Debug.Assert(_abortCts.Token.IsCancellationRequested);
            }
            catch (TimeoutException)
            {
                await _sm.Fire(Event.Error, ConfigError.Download_Timeout);
            }
            catch (NoProgressDetectedException)
            {
                await _sm.Fire(Event.Error, ConfigError.Download_NoProgress);
            }
            catch(Exception)
            {
                await _sm.Fire(Event.Error, ConfigError.Download_Unspecified);
            }
        }

        private async Task TransmitConifgurationAsync()
        {
            try
            {
                if (await _tps1ConfigService.CanPingTps1Async(_abortCts.Token))
                {
                    await _tps1ConfigService.SendConfigAsync(5000, _abortCts.Token);
                }
                else
                {
                    throw new Tps1UnreachableException();
                }
            }
            catch (OperationCanceledException)
            {
                Debug.Assert(_abortCts.Token.IsCancellationRequested);
            }
            catch (TimeoutException)
            {
                await _sm.Fire(Event.Error, ConfigError.TransmitConfig_Timeout);
            }
            catch(Tps1UnreachableException)
            {
                await _sm.Fire(Event.Error, ConfigError.TransmitConfig_Tps1Unreachable);
            }
            catch(FsProgExeException)
            {
                await _sm.Fire(Event.Error, ConfigError.TransmitConfig_FsProg);
            }
            catch (Exception)
            {
                await _sm.Fire(Event.Error, ConfigError.TransmitConfig_Unspecified);
            }
        }

        private async Task PrepareControlFileAsync(Tps1UpdaterSelector selector)
        {
            try
            {
                await _tps1UpdaterService.WriteControlFileAsync(selector, _abortCts.Token);
            }
            catch (OperationCanceledException)
            {
                Debug.Assert(_abortCts.Token.IsCancellationRequested);
            }
            catch (Exception)
            {
                await _sm.Fire(Event.Error, ConfigError.PrepareControlFile_Unspecified);
            }
        }

    }
}
