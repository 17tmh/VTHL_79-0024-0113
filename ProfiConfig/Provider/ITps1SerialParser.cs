using System;
using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.Provider
{
    public interface ITps1SerialParser
    {
        Task<bool> WaitTps1EnteredBootloader(int timeout, CancellationToken token);
        Task<bool> WaitTps1DownloadProgresses(int timeout, CancellationToken token);
        Task<bool> WaitTps1ExpectsConfiguration(int timeout, CancellationToken token);
        Task<bool> WaitTps1ExpectsUpdaterImage(int timeout, CancellationToken token);
        Task<bool> WaitTps1ExpectsTargetImage(int timeout, CancellationToken token);
        Task<bool> WaitTps1SuccessfulConfiguration(int timeout, CancellationToken token);

        void StopWaitTps1EnteredBootloader();
        void StopWaitTps1DownloadProgresses();
        void StopWaitTps1ExpectsConfiguration();
        void StopWaitTps1ExpectsUpdaterImage();
        void StopWaitTps1ExpectsTargetImage();
        void StopWaitTps1SuccessfulConfiguration();
    }
}