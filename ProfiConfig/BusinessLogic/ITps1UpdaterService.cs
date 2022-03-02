using ProfiConfig.Model;

namespace ProfiConfig.BusinessLogic
{
    public interface ITps1UpdaterService
    {
        void SetDevice(IProfinetDevice profinetDevice);
        void ValidateFiles();
    }
}