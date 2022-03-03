using ProfiConfig.Events;
using ProfiConfig.Services;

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

        public override void Execute(object _) => _infoViewService.ShowInfo();
    }
}
