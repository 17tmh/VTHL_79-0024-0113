using System;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.Provider
{
    public interface ISerialProvider
    {
        string Data { get; }
        event EventHandler DataReceived;

        void CleanUp();
        Task OpenSerialPortAsync(string port, int baudrate, int timeout, int progressTimeout, IProgress<object> progress);
        Task WriteFileAsync(string filePath, CancellationToken cancellationToken, IProgress<int> progressInPercent);
        Task WriteCharacterAsync(char command, CancellationToken cancellationToken);
        Task WriteLineAsync(string line, CancellationToken cancellationToken);
    }
}