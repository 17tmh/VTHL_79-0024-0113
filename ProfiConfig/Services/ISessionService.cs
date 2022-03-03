using ProfiConfig.Model;

namespace ProfiConfig.Services
{
    public interface ISessionService
    {
        ProfinetDeviceInfo Device { get; }
        int OrderId { get; }

        bool GetSessionInformation();
    }
}