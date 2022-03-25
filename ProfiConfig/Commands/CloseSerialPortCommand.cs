using ProfiConfig.Events;
using ProfiConfig.Provider;
using System.Diagnostics;
using ProfiConfig.Services;
using ProfiConfig.Utils;
using System.Threading.Tasks;
using System;

namespace ProfiConfig.Commands
{
    public class CloseSerialPortCommand : CommandBase
    {
        private readonly ISerialProvider _serialProvider;
        private readonly NewModuleService _newModuleService;

        public CloseSerialPortCommand(ISerialProvider serialProvider, NewModuleService newModuleService)
        {
            _serialProvider = serialProvider;
            _newModuleService = newModuleService;

            EventAggregator.Instance.Subscribe<InitializationCompletedEvent>(_ => IsEnabled = false);
            EventAggregator.Instance.Subscribe<SerialOpenedEvent>(_ => IsEnabled = true);
        }

        public override async void Execute(object _)
        {
            Debug.Assert(IsEnabled);

            if (await _newModuleService.TryCancel())
            {
                EventAggregator.Instance.Publish(new LogInfoEvent($"Canceled _newModuleService! {MiscUtils.GetThreadId()}"));
            }

            if (await _serialProvider.TryClose())
            {
                IsEnabled = false;
                EventAggregator.Instance.Publish(new SerialClosedEvent());
            }
        }
    }
}
