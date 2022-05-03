using ProfiConfig.Common.Model;

namespace ProfiConfig.WinForms.Services
{
    public interface ISessionService
    {
        ProfinetDevice Device { get; }
        int OrderId { get; }

        SessionDialogResult GetSessionInformation();
    }
}