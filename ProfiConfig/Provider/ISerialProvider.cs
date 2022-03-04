using System;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.Provider
{
    public interface ISerialProvider
    {
        void CleanUp();
        Task DownloadFileAsync(string filePath, CancellationToken cancellationToken, IProgress<int> progressInPercent);
        Task OpenSerialPortAsync(string port, int timeout, IProgress<object> p);
        Task PerformMotorolaSrecFileDownload(CancellationToken cancellationToken);
        Task StartDownloadedProgram(CancellationToken cancellationToken);
    }
}