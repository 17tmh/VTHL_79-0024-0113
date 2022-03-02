using ProfiConfig.Model;

namespace ProfiConfig.BusinessLogic
{
    public interface ITps1ConfigService
    {
        void SetDevice(IProfinetDevice profinetDevice);
        void ValidateFiles();
    }
}