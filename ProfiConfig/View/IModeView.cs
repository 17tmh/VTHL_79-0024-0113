using ProfiConfig.Services;

namespace ProfiConfig.View
{
    public interface IModeView
    {
        public NewModuleService.Mode GetMode();
    }
}