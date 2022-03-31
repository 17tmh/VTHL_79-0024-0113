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

        public override void Execute(object _)
        {
            Debug.Assert(IsEnabled);

            IsEnabled = false;

            //_ = await _newModuleService.TryCancelRun();
            //if (await _serialProvider.TryClose())
            //{
            //    EventAggregator.Instance.Publish(new SerialClosedEvent());
            //}
        }
    }
}
