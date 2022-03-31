using ProfiConfig.Events;
using ProfiConfig.Provider;
using System.Diagnostics;
using ProfiConfig.Services;
using ProfiConfig.Utils;
using System.Threading.Tasks;
using System;

namespace ProfiConfig.Commands
{
    public class CancelCommand : CommandBase
    {
        private readonly ISerialProvider _serialProvider;
        private readonly INewModuleService _newModuleService;

        public CancelCommand(ISerialProvider serialProvider, INewModuleService newModuleService)
        {
            _serialProvider = serialProvider;
            _newModuleService = newModuleService;

            EventAggregator.Instance.Subscribe<SerialOpenedEvent>(_ => IsEnabled = true);
            EventAggregator.Instance.Subscribe<ExitEvent>(_ => Execute(null));
        }

        public override async void Execute(object _)
        {
            IsEnabled = false;

            _ = await _newModuleService.TryCancelRun();
            if (await _serialProvider.TryClose())
            {
                EventAggregator.Instance.Publish(new SerialClosedEvent());
            }
        }
    }
}
