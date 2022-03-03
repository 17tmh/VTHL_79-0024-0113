using ProfiConfig.Model;

namespace ProfiConfig.Services
{
    public interface ITps1ConfigService
    {
        void SetDevice(IProfinetDevice profinetDevice);
        void ValidateFiles();
    }
}