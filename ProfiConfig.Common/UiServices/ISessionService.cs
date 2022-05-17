using ProfiConfig.Common.Model;

namespace ProfiConfig.Common.UiServices
{
    public enum SessionDialogResult
    {
        Valid,
        Invalid,
        Quit,
    }

    public interface ISessionService
    {
        ProfinetDevice Device { get; }
        int OrderId { get; }

        SessionDialogResult GetSessionInformation();
    }
}