using ProfiConfig.Events;
using ProfiConfig.Services;
using System.Diagnostics;

namespace ProfiConfig.Commands
{
    public class InfoCommand : CommandBase
    {
        private readonly IInfoService _infoViewService;

        public InfoCommand(IInfoService infoViewService)
        {
            _infoViewService = infoViewService;
            EventAggregator.Instance.Subscribe<InitializationCompletedEvent>(_ => IsEnabled = true);
        }

        public override void Execute(object _)
        {
            Debug.Assert(IsEnabled == true);
            _infoViewService.ShowInfo();
        }
    }
}
