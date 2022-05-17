using ProfiConfig.Common.Events;
using ProfiConfig.WinForms.Services;
using System.Diagnostics;

namespace ProfiConfig.Common.TempCommand
{
    public class ResetCommand : CommandBase
    {
        private readonly CleanupService _cleanupService;

        public ResetCommand(CleanupService cleanupService)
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
