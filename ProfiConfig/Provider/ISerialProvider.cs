using System;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.Provider
{
    public interface ISerialProvider
    {
        //Tps1UartParser.ParsingResult Tps1ParsingResult { get; }
        //event EventHandler DataReceived;

        string Data { get; }
        event EventHandler DataReceived;

        void CleanUp();
        Task DownloadFileAsync(string filePath, CancellationToken cancellationToken, IProgress<int> progressInPercent);
        Task OpenSerialPortAsync(string port, int baudrate, int timeout, int progressTimeout, IProgress<object> progress);
        Task PerformMotorolaSrecFileDownloadAsync(CancellationToken cancellationToken);
        Task StartDownloadedProgramAsync(CancellationToken cancellationToken);
    }
}