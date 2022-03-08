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
            WaitingForStart,
            Download,
            WaitingForPrecessingEraseFlash,
            WaitingForPrecessingStarter,
            TransmitConfiguration,
            UpdateUpdater,
            UpdateTarget,
        }

        public enum Event
        {
            ModeSelected,
            ForceStart,
            DownloadFinished,
            Abort,

            // From Tps1UartParser
            Tps1EnteredBootloader,
            Tps1FinishedDownload,
            Tps1ExpectsConfiguration,
            Tps1ExpectsUpdaterImage,
            Tps1ExpectsTargetImage,
            Tps1SuccessfulConfiguration
        }

        public ConfigMode Mode { get; set; }
        private AsyncActiveStateMachine<State, Event> _sm;

        private CancellationTokenSource _smCts;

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

            EventAggregator.Instance.Subscribe<SerialPortClosedEvent>(_ => _sm.Fire(Event.Abort));

            _sm.Start();
        }

        public void ModeSelected() => _sm.Fire(Event.ModeSelected);
        public void ForceStart() => _sm.Fire(Event.ForceStart);
        public void Abort() => _sm.Fire(Event.Abort);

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
                    case Tps1UartParser.ParsingResult.Tps1FinishedDownload:
                        _sm.Fire(Event.Tps1FinishedDownload);
                        break;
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

            SetUpInitialState(builder);
            SetUpHierarchy(builder);
            SetUpStates(builder);

            _sm = builder.Build().CreateActiveStateMachine();
        }

        private void SetUpStates(StateMachineDefinitionBuilder<State, Event> builder)
        {
            builder
                .In(State.Idle)
                .On(Event.ModeSelected)
                .Goto(State.WaitingForStart);

            builder
                .In(State.Active)
                .ExecuteOnEntry(SetUpCts)
                .ExecuteOnExit(CleanUpCts)
                .On(Event.Abort)
                .Goto(State.Idle);

            builder
                .In(State.WaitingForStart)
                .ExecuteOnExit(() => _file = Tps1BootLoaderService.BootLoaderFile.EraseFlash)
                .On(Event.ForceStart)
                .Goto(State.Download)
                .On(Event.Tps1EnteredBootloader)
                .Goto(State.Download);

            builder
                .In(State.Download)
                .ExecuteOnEntry(async () => await DownloadAsync(_file, _smCts.Token));
        }

        private void SetUpCts()
        {
            _smCts = new CancellationTokenSource();
        }

        private void CleanUpCts()
        {
            _smCts?.Dispose();
            _smCts = null;
        }


        private void SetUpHierarchy(StateMachineDefinitionBuilder<State, Event> builder)
        {
            builder
                .DefineHierarchyOn(State.Active)
                .WithHistoryType(HistoryType.None)
                .WithInitialSubState(State.WaitingForStart)
                .WithSubState(State.Download)
                .WithSubState(State.WaitingForPrecessingEraseFlash)
                .WithSubState(State.WaitingForPrecessingStarter)
                .WithSubState(State.TransmitConfiguration)
                .WithSubState(State.UpdateUpdater)
                .WithSubState(State.UpdateTarget);
        }

        private void SetUpInitialState(StateMachineDefinitionBuilder<State, Event> builder)
        {
            builder.WithInitialState(State.Idle);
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
            _sm.TransitionDeclined += (_, ea) => Debug.WriteLine($"TransitionDeclined: State {ea.StateId} does not handle {ea.EventId}!");
            _sm.TransitionExceptionThrown += (_, ea) => Debug.WriteLine($"TransitionExceptionThrown: {ea.Exception.Message}");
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
            catch (NoProgressDetectedException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}
