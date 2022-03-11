using System;
using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.Services
{
    public interface ITps1BootLoaderService
    {
        void ValidateFiles();

        Task DownloadFile(Tps1BootLoaderFile file, int timeout, CancellationToken token, IProgress<int> progressInPercent);
        Task PerformMotorolaSrecFileDownload(int timeout, CancellationToken cancellationToken);
        Task StartDownloadedProgram(int timeout, CancellationToken cancellationToken);
    }
}