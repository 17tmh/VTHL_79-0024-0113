using ProfiConfig.Model;

namespace ProfiConfig.Services
{
    public interface ISessionService
    {
        ProfinetDevice Device { get; }
        int OrderId { get; }

        SessionDialogResult GetSessionInformation();
    }
}