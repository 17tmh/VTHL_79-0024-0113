using ProfiConfig.Common.Events;
using ProfiConfig.Services;
using System.Diagnostics;

namespace ProfiConfig.Commands
{
    public class ResetCommand : CommandBase
    {
        private readonly ICleanupService _cleanupService;

        public ResetCommand(ICleanupService cleanupService)
        {
            _cleanupService = cleanupService;

            EventAggregator.Instance.Subscribe<SerialOpenedEvent>(_ => IsEnabled = true);
        }

        public override async void Execute(object _)
        {
            Debug.Assert(IsEnabled);

            IsEnabled = false;
            await _cleanupService.Reset();
        }
    }
}
