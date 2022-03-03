using ProfiConfig.Model;

namespace ProfiConfig.Services
{
    public interface ITps1UpdaterService
    {
        void SetDevice(IProfinetDevice profinetDevice);
        void ValidateFiles();
    }
}