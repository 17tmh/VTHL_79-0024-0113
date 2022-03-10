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
    public enum ConfigStateMachineMode
    {
        EraseFlash,
        FullInit,
    }

    public enum ConfigStateMachineState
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

    public enum ConfigStateMachineEvent
    {
        // External
        ExternalModeSelected,
        ExternalForceStart,
        ExternalAbort,

        // Internal
        InternalFinished,
        InternalError,

        // From Tps1UartParser
        Tps1EnteredBootloader,
        Tps1ExpectsConfiguration,
        Tps1ExpectsUpdaterImage,
        Tps1ExpectsTargetImage,
        Tps1SuccessfulConfiguration,
    }

    public enum ConfigStateMachineError
    {
        TimeoutTps1,
        Download_Timeout,
        Download_NoProgress,
        Download_Unspecified,
        TransmitConfig_Timeout,
        TransmitConfig_Tps1Unreachable,
        TransmitConfig_FsProg,
        TransmitConfig_Unspecified,
        PrepareControlFile_Unspecified
    }

    public class ConfigStateMachine : IConfigStateMachine
    {
        public event EventHandler EnterWaitForStart;
        public event EventHandler LeaveWaitForStart;
        public event EventHandler EraseFlashSuccess;
        public event EventHandler FullInitSuccess;

        private AsyncActiveStateMachine<ConfigStateMachineState, ConfigStateMachineEvent> _sm;

        private ConfigStateMachineMode _mode;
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
            SubscribeTps1ParserEvents();
            SetUpDebugInfo();
            SetUpEventAggregator();

            _sm.Start();
        }

        private void SetUpEventAggregator()
        {
            EventAggregator.Instance.Subscribe<SerialClosedEvent>(_ => ExternalAbort());
            _sm.TransitionBegin += (_, ea) => EventAggregator.Instance.Publish(new StateMachineTransitionEvent(ea.StateId, ea.EventId, ea.EventArgument));
        }

        public void ExternalModeSelected(ConfigStateMachineMode mode) => _sm.Fire(ConfigStateMachineEvent.ExternalModeSelected, mode);
        public void ExternalForceStart() => _sm.Fire(ConfigStateMachineEvent.ExternalForceStart);

        /// <summary>
        /// ExternalAbort is called through the EventAggregator.
        /// Therefore it is private and *not* part of the interface.
        /// </summary>
        private void ExternalAbort()
        {
            _abortCts?.Cancel();
            _sm.Fire(ConfigStateMachineEvent.ExternalAbort);
        }



        private void SubscribeTps1ParserEvents()
        {
            //_tps1UartParser.EventFound += (_, _) =>
            //{
            //    switch (_tps1UartParser.Result)
            //    {
            //        case Tps1UartParser.ParsingResult.None:
            //            throw new ReachedUnreachableCodeException();
            //        case Tps1UartParser.ParsingResult.Tps1EnteredBootloader:
            //            _sm.Fire(ConfigStateMachineEvent.Tps1EnteredBootloader);
            //            break;
            //        case Tps1UartParser.ParsingResult.Tps1DownloadProgresses:
            //            throw new ReachedUnreachableCodeException();
            //        case Tps1UartParser.ParsingResult.Tps1ExpectsConfiguration:
            //            _sm.Fire(ConfigStateMachineEvent.Tps1ExpectsConfiguration);
            //            break;
            //        case Tps1UartParser.ParsingResult.Tps1ExpectsUpdaterImage:
            //            _sm.Fire(ConfigStateMachineEvent.Tps1ExpectsUpdaterImage);
            //            break;
            //        case Tps1UartParser.ParsingResult.Tps1ExpectsTargetImage:
            //            _sm.Fire(ConfigStateMachineEvent.Tps1ExpectsTargetImage);
            //            break;
            //        case Tps1UartParser.ParsingResult.Tps1SuccessfulConfiguration:
            //            _sm.Fire(ConfigStateMachineEvent.Tps1SuccessfulConfiguration);
            //            break;
            //        default:
            //            throw new ReachedUnreachableCodeException();
            //    }
            //};
        }

        private void BuildStateMachine()
        {
            var builder = new StateMachineDefinitionBuilder<ConfigStateMachineState, ConfigStateMachineEvent>();
            SetUpStateHierarchy(builder);
            SetUpStateBehavior(builder);
            _sm = builder.Build().CreateActiveStateMachine();
        }

        private void SetUpStateHierarchy(StateMachineDefinitionBuilder<ConfigStateMachineState, ConfigStateMachineEvent> builder)
        {
            builder.WithInitialState(ConfigStateMachineState.Idle);

            builder
                .DefineHierarchyOn(ConfigStateMachineState.Running)
                .WithHistoryType(HistoryType.None)
                .WithInitialSubState(ConfigStateMachineState.WaitForStart)
                .WithSubState(ConfigStateMachineState.DownloadFile)
                .WithSubState(ConfigStateMachineState.TransmitConfiguration)
                .WithSubState(ConfigStateMachineState.PrepareControlFile)
                .WithSubState(ConfigStateMachineState.WaitForTps1);

            builder
                .DefineHierarchyOn(ConfigStateMachineState.WaitForTps1)
                .WithHistoryType(HistoryType.None)
                .WithInitialSubState(ConfigStateMachineState.ProcessEraseFlash)
                .WithSubState(ConfigStateMachineState.ProcessStarter)
                .WithSubState(ConfigStateMachineState.ProcessConfiguration)
                .WithSubState(ConfigStateMachineState.ProcessUpdater)
                .WithSubState(ConfigStateMachineState.ProcessTarget);
        }

        private void SetUpStateBehavior(StateMachineDefinitionBuilder<ConfigStateMachineState, ConfigStateMachineEvent> builder)
        {
            builder
                .In(ConfigStateMachineState.Idle)
                .On(ConfigStateMachineEvent.ExternalModeSelected)
                .Goto(ConfigStateMachineState.WaitForStart)
                .Execute<ConfigStateMachineMode>(mode => _mode = mode);

            builder
                .In(ConfigStateMachineState.Running)
                .ExecuteOnEntry(EnableExternalAbort)
                .ExecuteOnExit(DisableExternalAbort)
                .ExecuteOnExit(_tps1UpdaterService.DeleteControlFile)
                .On(ConfigStateMachineEvent.InternalError).Goto(ConfigStateMachineState.Idle)
                .On(ConfigStateMachineEvent.ExternalAbort).Goto(ConfigStateMachineState.Idle);

            builder
                .In(ConfigStateMachineState.WaitForTps1)
                .ExecuteOnEntry(() => StartTimeoutTps1Task(_timeout))
                .ExecuteOnExit(() => StopTimeoutTps1Task());

            builder
                .In(ConfigStateMachineState.WaitForStart)
                .ExecuteOnEntry(() => EnterWaitForStart?.Invoke(this, EventArgs.Empty))
                .ExecuteOnExit(() => LeaveWaitForStart?.Invoke(this, EventArgs.Empty))
                .ExecuteOnExit(() => _file = Tps1BootLoaderFile.EraseFlash)
                .On(ConfigStateMachineEvent.ExternalForceStart).Goto(ConfigStateMachineState.DownloadFile)
                .On(ConfigStateMachineEvent.Tps1EnteredBootloader).Goto(ConfigStateMachineState.DownloadFile);

            builder
                .In(ConfigStateMachineState.DownloadFile)
                .ExecuteOnEntry(() => DownloadAsync(_file))
                .ExecuteOnExit(() => _timeout = 15000)
                .On(ConfigStateMachineEvent.InternalFinished)
                .If(() => _file == Tps1BootLoaderFile.EraseFlash).Goto(ConfigStateMachineState.ProcessEraseFlash)
                .If(() => _file == Tps1BootLoaderFile.Starter).Goto(ConfigStateMachineState.ProcessStarter);

            builder
                .In(ConfigStateMachineState.TransmitConfiguration)
                .ExecuteOnEntry(() => TransmitConifgurationAsync())
                .ExecuteOnExit(() => _timeout = 15000)
                .On(ConfigStateMachineEvent.InternalFinished).Goto(ConfigStateMachineState.ProcessConfiguration);

            builder
                .In(ConfigStateMachineState.PrepareControlFile)
                .ExecuteOnEntry(() => PrepareControlFileAsync(_selector))
                .ExecuteOnExit(() => _timeout = 30000)
                .On(ConfigStateMachineEvent.InternalFinished)
                .If(() => _selector == Tps1UpdaterSelector.Updater).Goto(ConfigStateMachineState.ProcessUpdater)
                .If(() => _selector == Tps1UpdaterSelector.Target).Goto(ConfigStateMachineState.ProcessTarget);

            builder
                .In(ConfigStateMachineState.ProcessEraseFlash)
                .ExecuteOnExit(() => _file = Tps1BootLoaderFile.Starter)
                .On(ConfigStateMachineEvent.Tps1EnteredBootloader)
                .If(() => _mode == ConfigStateMachineMode.EraseFlash).Goto(ConfigStateMachineState.Idle)
                .Execute(() => EraseFlashSuccess?.Invoke(this, EventArgs.Empty))
                .If(() => _mode == ConfigStateMachineMode.FullInit).Goto(ConfigStateMachineState.DownloadFile);

            builder
                .In(ConfigStateMachineState.ProcessStarter)
                .On(ConfigStateMachineEvent.Tps1ExpectsConfiguration).Goto(ConfigStateMachineState.TransmitConfiguration);

            builder
                .In(ConfigStateMachineState.ProcessConfiguration)
                .ExecuteOnExit(() => _selector = Tps1UpdaterSelector.Updater)
                .On(ConfigStateMachineEvent.Tps1ExpectsUpdaterImage).Goto(ConfigStateMachineState.PrepareControlFile);

            builder
                .In(ConfigStateMachineState.ProcessUpdater)
                .ExecuteOnExit(() => _selector = Tps1UpdaterSelector.Target)
                .On(ConfigStateMachineEvent.Tps1ExpectsTargetImage).Goto(ConfigStateMachineState.PrepareControlFile);

            builder
                .In(ConfigStateMachineState.ProcessTarget)
                .On(ConfigStateMachineEvent.Tps1SuccessfulConfiguration).Goto(ConfigStateMachineState.Idle)
                .Execute(() => FullInitSuccess?.Invoke(this, EventArgs.Empty));
        }

        private void EnableExternalAbort()
        {
            _abortCts = new CancellationTokenSource();
        }

        private void DisableExternalAbort()
        {
            _abortCts?.Dispose();
            _abortCts = null;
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
                await _sm.Fire(ConfigStateMachineEvent.InternalError, ConfigStateMachineError.TimeoutTps1);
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
                await _sm.Fire(ConfigStateMachineEvent.InternalFinished);
            }
            catch (OperationCanceledException)
            {
                Debug.Assert(_abortCts.Token.IsCancellationRequested);
            }
            catch (TimeoutException)
            {
                await _sm.Fire(ConfigStateMachineEvent.InternalError, ConfigStateMachineError.Download_Timeout);
            }
            catch (NoProgressDetectedException)
            {
                await _sm.Fire(ConfigStateMachineEvent.InternalError, ConfigStateMachineError.Download_NoProgress);
            }
            catch(Exception)
            {
                await _sm.Fire(ConfigStateMachineEvent.InternalError, ConfigStateMachineError.Download_Unspecified);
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
                await _sm.Fire(ConfigStateMachineEvent.InternalError, ConfigStateMachineError.TransmitConfig_Timeout);
            }
            catch(Tps1UnreachableException)
            {
                await _sm.Fire(ConfigStateMachineEvent.InternalError, ConfigStateMachineError.TransmitConfig_Tps1Unreachable);
            }
            catch(FsProgExeException)
            {
                await _sm.Fire(ConfigStateMachineEvent.InternalError, ConfigStateMachineError.TransmitConfig_FsProg);
            }
            catch (Exception)
            {
                await _sm.Fire(ConfigStateMachineEvent.InternalError, ConfigStateMachineError.TransmitConfig_Unspecified);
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
                await _sm.Fire(ConfigStateMachineEvent.InternalError, ConfigStateMachineError.PrepareControlFile_Unspecified);
            }
        }

    }
}
