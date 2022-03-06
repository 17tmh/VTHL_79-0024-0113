using Appccelerate.StateMachine;
using Appccelerate.StateMachine.AsyncMachine;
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

        enum State
        {
            Idle,
            Active,
            WaitingForStart,
        }

        public enum Event
        {
            BeginNewModule,
        }

        public ConfigMode Mode { get; set; }
        private AsyncActiveStateMachine<State, Event> _sm;

        public ConfigStateMachine()
        {
            BuildStateMachine();
            SetUpDebugInfo();
        }

        private void BuildStateMachine()
        {
            var builder = new StateMachineDefinitionBuilder<State, Event>();

            builder.WithInitialState(State.Idle);

            builder
                .DefineHierarchyOn(State.Active)
                .WithHistoryType(HistoryType.None)
                .WithInitialSubState(State.WaitingForStart);

            //builder
            //    .In(State.Active)
            //    .On

            _sm = builder.Build().CreateActiveStateMachine();
        }

        private void SetUpDebugInfo()
        {
            _sm.TransitionDeclined += (_, ea) => Debug.WriteLine($"TransitionDeclined: State {ea.StateId} does not handle {ea.EventId}!");
            _sm.TransitionExceptionThrown += (_, ea) => Debug.WriteLine($"TransitionExceptionThrown: {ea.Exception.Message}");
            _sm.TransitionBegin += (_, ea) => Debug.WriteLine($"TransitionBegin: {ea.StateId} / {ea.EventId}");
            _sm.TransitionCompleted += (_, ea) => Debug.WriteLine($"TransitionCompleted: {ea.StateId} / {ea.EventId}");
        }
    }
}
