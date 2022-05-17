using ProfiConfig.Common;
using ProfiConfig.WinForms.View;

namespace ProfiConfig.WinForms.Services
{
    public class GetNewModuleModeService : IGetNewModuleModeService
    {
        public NewModuleMode GetMode()
        {
            return new ModeView().GetMode();
        }
    }
}
