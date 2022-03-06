using Appccelerate.StateMachine;
using Appccelerate.StateMachine.AsyncMachine;
using ProfiConfig.Events;
using ProfiConfig.Services;
using ProfiConfig.Provider;
using System;

using System.Diagnostics;
using ProfiConfig.Exceptions;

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
            Start,
            Tps1ExpectsCommand,
            Tps1ShowsDownloadProgress,
            Tps1ExpectsConfiguration,
            Tps1ExpectsUpdaterImage,
            Tps1ExpectsTargetImage,
            Tps1ShowsSuccessfulConfiguration,
            DownloadFinished,
            Abort,
        }

        public ConfigMode Mode { get; set; }
        private AsyncActiveStateMachine<State, Event> _sm;

        private ISerialProvider _serialProvider;
        private ITps1BootLoaderService _tps1BootLoaderService;
        private ITps1ConfigService _tps1ConfigService;
        private ITps1UpdaterService _tps1UpdaterService;

        public ConfigStateMachine(ISerialProvider serialProvider,
                                  ITps1BootLoaderService tps1BootLoaderService,
                                  ITps1ConfigService tps1ConfigService,
                                  ITps1UpdaterService tps1UpdaterService)
        {
            _serialProvider = serialProvider;
            _tps1BootLoaderService = tps1BootLoaderService;
            _tps1ConfigService = tps1ConfigService;
            _tps1UpdaterService = tps1UpdaterService;

            BuildStateMachine();
            SubscribeTps1Events();
            SetUpEventAggregrator();
            SetUpDebugInfo();

            _sm.Start();
        }

        private void SubscribeTps1Events()
        {
            _serialProvider.Tps1Event += (_, _) =>
            {
                switch (_serialProvider.Tps1ParsingResult)
                {
                    case Tps1UartParser.ParsingResult.None:
                        throw new ReachedUnreachableCodeException();
                    case Tps1UartParser.ParsingResult.Tps1ExpectsCommand:
                        _sm.Fire(Event.Tps1ExpectsCommand);
                        break;
                    case Tps1UartParser.ParsingResult.Tps1ShowsDownloadProgress:
                        _sm.Fire(Event.Tps1ShowsDownloadProgress);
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
                    case Tps1UartParser.ParsingResult.Tps1ShowsSuccessfulConfiguration:
                        _sm.Fire(Event.Tps1ShowsSuccessfulConfiguration);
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

        private void SetUpEventAggregrator()
        {
            _sm.TransitionCompleted += (_, ea) => EventAggregator.Instance.Publish(new LeaveStateEvent(ea.StateId));
            _sm.TransitionCompleted += (_, ea) => EventAggregator.Instance.Publish(new EnterStateEvent(ea.NewStateId));
        }

        private void SetUpStates(StateMachineDefinitionBuilder<State, Event> builder)
        {
            builder
                .In(State.Idle)
                .On(Event.ModeSelected)
                .Goto(State.WaitingForStart);

            builder
                .In(State.Active)
                .On(Event.Abort)
                .Goto(State.Idle);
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

        public void Fire(Event @event)
        {
            _sm.Fire(@event);
        }

        private void SetUpDebugInfo()
        {
            _sm.TransitionDeclined += (_, ea) => Debug.WriteLine($"TransitionDeclined: State {ea.StateId} does not handle {ea.EventId}!");
            _sm.TransitionExceptionThrown += (_, ea) => Debug.WriteLine($"TransitionExceptionThrown: {ea.Exception.Message}");
            _sm.TransitionBegin += (_, ea) => Debug.WriteLine($"TransitionBegin: {ea.StateId} / {ea.EventId}");
            _sm.TransitionCompleted += (_, ea) => Debug.WriteLine($"TransitionCompleted: From {ea.StateId} on {ea.EventId} to {ea.NewStateId}.");
        }

    }
}
