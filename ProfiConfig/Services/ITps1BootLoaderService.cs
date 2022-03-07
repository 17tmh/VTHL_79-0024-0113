using System;
using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.Services
{
    public interface ITps1BootLoaderService
    {
        void ValidateFiles();

        Task PerformMotorolaSrecFileDownloadAsync(int timeout, CancellationToken cancellationToken);
        Task StartDownloadedProgramAsync(int timeout, CancellationToken cancellationToken);
        Task DownloadFileAsync(Tps1BootLoaderService.BootLoaderFile file, int timeout, CancellationToken token, IProgress<int> progressInPercent);
    }
}