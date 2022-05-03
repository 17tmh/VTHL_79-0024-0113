using ProfiConfig.WinForms.Services;
using System.Diagnostics;

namespace ProfiConfig.WinForms.Commands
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
