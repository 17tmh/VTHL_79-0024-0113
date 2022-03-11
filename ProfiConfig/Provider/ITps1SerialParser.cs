using System;
using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.Provider
{
    public interface ITps1SerialParser
    {
        Task WaitTps1EnteredBootloader(int timeout, CancellationToken token);
        Task WaitTps1DownloadProgresses(int timeout, CancellationToken token);
        Task WaitTps1ExpectsConfiguration(int timeout, CancellationToken token);
        Task WaitTps1ExpectsUpdaterImage(int timeout, CancellationToken token);
        Task WaitTps1ExpectsTargetImage(int timeout, CancellationToken token);
        Task WaitTps1SuccessfulConfiguration(int timeout, CancellationToken token);
    }
}