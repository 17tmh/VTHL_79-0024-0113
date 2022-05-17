using ProfiConfig.Common.UiServices;
using System.Diagnostics;

namespace ProfiConfig.Common.TempCommand
{
    public class ShowInfoCommand : CommandBase
    {
        private readonly IInfoService _infoViewService;

        public ShowInfoCommand(IInfoService infoViewService, IToolsCommand otherCommand)
        {
            _infoViewService = infoViewService;
            WireIsEnabledSymmetricWith(otherCommand);
        }

        public override void Execute(object _)
        {
            Debug.Assert(IsEnabled);
            _infoViewService.ShowInfo();
        }
    }
}
