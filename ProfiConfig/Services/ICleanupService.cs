using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
