using System;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.BusinessLogic
{
    public interface ISerialProvider
    {
        void DisposeSerialPort();
        Task DownloadFileAsync(string filePath, CancellationToken cancellationToken, IProgress<int> progressInPercent);
        Task OpenSerialPortAsync(string port, CancellationToken cancellationToken, Action<string> OnDataReceived, Action<SerialError> OnErrorReceived, IProgress<object> p);
        Task PerformMotorolaSrecFileDownload(CancellationToken cancellationToken);
        Task StartDownloadedProgram(CancellationToken cancellationToken);
    }
}