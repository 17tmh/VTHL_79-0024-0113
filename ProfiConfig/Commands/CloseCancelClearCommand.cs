using ProfiConfig.Events;
using ProfiConfig.Provider;
using System.Diagnostics;
using ProfiConfig.Services;
using ProfiConfig.Utils;
using System.Threading.Tasks;
using System;

namespace ProfiConfig.Commands
{
    public class CloseCancelClearCommand : CommandBase
    {
        private readonly ICleanupService _cleanupService;

        public CloseCancelClearCommand(ICleanupService cleanupService)
        {
            _cleanupService = cleanupService;

            EventAggregator.Instance.Subscribe<SerialOpenedEvent>(_ => IsEnabled = true);
        }

        public override async void ExecuteAsync(object _)
        {
            Debug.Assert(IsEnabled);

            IsEnabled = false;
            await _cleanupService.CloseCancelClear();
        }
    }
}
