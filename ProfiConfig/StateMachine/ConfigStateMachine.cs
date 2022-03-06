using Appccelerate.StateMachine;
using Appccelerate.StateMachine.AsyncMachine;
using ProfiConfig.Events;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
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

        public ConfigStateMachine()
        {
            BuildAndStartStateMachine();
        }

        private void BuildAndStartStateMachine()
        {
            var builder = new StateMachineDefinitionBuilder<State, Event>();

            builder.WithInitialState(State.Idle);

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

            builder
                .In(State.Idle)
                .On(Event.ModeSelected)
                .Goto(State.WaitingForStart);

            builder
                .In(State.Active)
                .On(Event.Abort)
                .Goto(State.Idle);

            _sm = builder.Build().CreateActiveStateMachine();

            _sm.TransitionCompleted += (_, ea) => EventAggregator.Instance.Publish(new LeaveStateEvent(ea.StateId));
            _sm.TransitionCompleted += (_, ea) => EventAggregator.Instance.Publish(new EnterStateEvent(ea.NewStateId));

            SetUpDebugInfo();

            _sm.Start();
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
