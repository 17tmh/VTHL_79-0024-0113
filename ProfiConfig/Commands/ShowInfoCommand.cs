using ProfiConfig.Events;
using ProfiConfig.Services;
using System.Diagnostics;

namespace ProfiConfig.Commands
{
    public class ShowInfoCommand : CommandBase
    {
        private readonly IInfoService _infoViewService;

        public ShowInfoCommand(IInfoService infoViewService, IToolsCommand otherCommand)
        {
            _infoViewService = infoViewService;
            WireIsEnabledSymmetricWith(otherCommand);
        }

        public override void ExecuteAsync(object _)
        {
            Debug.Assert(IsEnabled);
            _infoViewService.ShowInfo();
        }
    }
}
