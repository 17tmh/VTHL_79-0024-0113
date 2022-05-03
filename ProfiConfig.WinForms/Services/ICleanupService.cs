namespace ProfiConfig.WinForms.Services
{
    public interface ICleanupService
    {
        event EventHandler ErrorStateChanged;
        bool ErrorDetected { get; }

        Task Reset();
        Task Exit();
    }
}
