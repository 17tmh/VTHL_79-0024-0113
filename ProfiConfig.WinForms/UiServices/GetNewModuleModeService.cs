using ProfiConfig.Common.UiServices;
using ProfiConfig.WinForms.View;

namespace ProfiConfig.WinForms.UiServices
{
    public class GetNewModuleModeService : IGetNewModuleModeService
    {
        public NewModuleMode GetMode()
        {
            return new ModeView().GetMode();
        }
    }
}
