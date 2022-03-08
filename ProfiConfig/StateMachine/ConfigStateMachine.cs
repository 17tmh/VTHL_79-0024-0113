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
            Active,
            WaitForStart,
            Download,
            WaitForTps1ProcessEraseFlash,
            WaitForTps1ProcessStarter,
            TransmitConfiguration,
            UpdateUpdater,
            UpdateTarget,
        }

        public enum Event
        {  
            // Internal
            DownloadFinished,
            TimeoutInternal,
            TimeoutTps1,
            Error,

            // From Application
            ModeSelected,
            ForceStart,

            // From Tps1UartParser
            Tps1EnteredBootloader,
            Tps1ExpectsConfiguration,
            Tps1ExpectsUpdaterImage,
            Tps1ExpectsTargetImage,
            Tps1SuccessfulConfiguration,
        }

        public ConfigMode Mode { get; set; }

        private AsyncActiveStateMachine<State, Event> _sm;

        private CancellationTokenSource _abortCts;
        private CancellationTokenSource _timeoutTps1Cts;

        private Tps1BootLoaderService.BootLoaderFile _file;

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

            EventAggregator.Instance.Subscribe<SerialClosedEvent>(_ => Abort());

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

            SetUpHierarchy(builder);
            SetUpStateBehavior(builder);

            _sm = builder.Build().CreateActiveStateMachine();
        }

        private void SetUpStateBehavior(StateMachineDefinitionBuilder<State, Event> builder)
        {
            builder
                .In(State.Idle)
                .On(Event.ModeSelected)
                .Goto(State.WaitForStart);

            builder
                .In(State.Active)
                .ExecuteOnEntry(EnableAbort)
                .ExecuteOnExit(DisableAbort)
                .On(Event.TimeoutInternal)
                .Goto(State.Idle)
                .On(Event.TimeoutTps1)
                .Goto(State.Idle)
                .On(Event.Error)
                .Goto(State.Idle);

            builder
                .In(State.WaitForStart)
                .ExecuteOnExit(() => _file = Tps1BootLoaderService.BootLoaderFile.EraseFlash)
                .On(Event.ForceStart)
                .Goto(State.Download)
                .On(Event.Tps1EnteredBootloader)
                .Goto(State.Download);

            builder
                .In(State.Download)
                .ExecuteOnEntry(async () => await DownloadAsync(_file, _abortCts.Token))
                .On(Event.DownloadFinished)
                .If(() => _file == Tps1BootLoaderService.BootLoaderFile.EraseFlash)
                .Goto(State.WaitForTps1ProcessEraseFlash)
                .If(() => _file == Tps1BootLoaderService.BootLoaderFile.Starter)
                .Goto(State.WaitForTps1ProcessStarter);

            builder
                .In(State.WaitForTps1ProcessEraseFlash)
                .ExecuteOnEntry(() => StartTimeoutTps1Task(15000))
                .ExecuteOnExit(() =>
                {
                    StopTimeoutTps1Task();
                    _file = Tps1BootLoaderService.BootLoaderFile.Starter;
                })
                .On(Event.Tps1EnteredBootloader)
                .If(() => Mode == ConfigMode.EraseFlash)
                .Goto(State.Idle)
                .If(() => Mode == ConfigMode.FullInit)
                .Goto(State.Download);

            builder
                .In(State.WaitForTps1ProcessStarter)
                .ExecuteOnEntry(() => StartTimeoutTps1Task(150000))
                .ExecuteOnExit(() => StopTimeoutTps1Task())
                .On(Event.Tps1ExpectsConfiguration)
                .Goto(State.TransmitConfiguration);


        }

        public void Abort()
        {
            _abortCts?.Cancel();
            _sm.Fire(Event.Error);
        }

        private void EnableAbort()
        {
            _abortCts = new CancellationTokenSource();
        }

        private void DisableAbort()
        {
            _abortCts?.Dispose();
            _abortCts = null;
        }


        private void SetUpHierarchy(StateMachineDefinitionBuilder<State, Event> builder)
        {
            builder.WithInitialState(State.Idle);

            builder
                .DefineHierarchyOn(State.Active)
                .WithHistoryType(HistoryType.None)
                .WithInitialSubState(State.WaitForStart)
                .WithSubState(State.Download)
                .WithSubState(State.WaitForTps1ProcessEraseFlash)
                .WithSubState(State.WaitForTps1ProcessStarter);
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
            _sm.TransitionExceptionThrown += (_, ea) =>
            {
                Debug.WriteLine($"TransitionExceptionThrown: {ea.Exception.Message}");
                Debug.Assert(false);
            };

            _sm.TransitionDeclined += (_, ea) => Debug.WriteLine($"TransitionDeclined: State {ea.StateId} does not handle {ea.EventId}!");
            _sm.TransitionBegin += (_, ea) => Debug.WriteLine($"TransitionBegin: {ea.StateId} / {ea.EventId}");
            _sm.TransitionCompleted += (_, ea) => Debug.WriteLine($"TransitionCompleted: From {ea.StateId} on {ea.EventId} to {ea.NewStateId}.");
        }


        private async Task DownloadAsync(Tps1BootLoaderService.BootLoaderFile file, CancellationToken token)
        {
            try
            {
                await _tps1BootLoaderService.PerformMotorolaSrecFileDownloadAsync(1000, token);
                await Task.Delay(500, token);
                await _tps1BootLoaderService.DownloadFileAsync(file, 30000, token, null);
                await Task.Delay(500, token);
                await _tps1BootLoaderService.StartDownloadedProgramAsync(1000, token);
                await _sm.Fire(Event.DownloadFinished);
            }
            catch(TimeoutException)
            {
                await _sm.Fire(Event.TimeoutInternal);
            }
            catch (NoProgressDetectedException)
            {
                await _sm.Fire(Event.Error);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void StartTimeoutTps1Task(int timeout)
        {
            _ = FireTimeoutTp1After(timeout);
        }

        private void StopTimeoutTps1Task()
        {
            _timeoutTps1Cts?.Cancel();
        }

        private async Task FireTimeoutTp1After(int timeout)
        {
            try
            {
                _timeoutTps1Cts = new CancellationTokenSource();
                await Task.Delay(timeout, _timeoutTps1Cts.Token);
                await _sm.Fire(Event.TimeoutTps1);
            }
            catch (TaskCanceledException)
            {
            }
            finally
            {
                _timeoutTps1Cts.Dispose();
                _timeoutTps1Cts = null;
            }
        }

        //private async Task TransmitConifgurationAsync()
        //{

        //}
        
    }
}
