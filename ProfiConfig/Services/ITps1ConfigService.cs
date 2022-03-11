using ProfiConfig.Model;
using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.Services
{
    public interface ITps1ConfigService
    {
        void ConsumeSelectedDevice();
        void ValidateFiles();
        Task<bool> CanPingTps1Async(CancellationToken token);
        Task SendConfigAsync(int timeout, CancellationToken token);
    }
}