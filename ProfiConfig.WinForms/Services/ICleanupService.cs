using System;
using System.Threading.Tasks;

namespace ProfiConfig.Services
{
    public interface ICleanupService
    {
        event EventHandler ErrorStateChanged;
        bool ErrorDetected { get; }

        Task Reset();
        Task Exit();
    }
}
