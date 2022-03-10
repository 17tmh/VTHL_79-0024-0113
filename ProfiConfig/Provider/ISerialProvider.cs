using System;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.Provider
{
    public interface ISerialProvider
    {
        bool IsOpen { get; }

        bool TryCloseSerialPort();
        Task OpenSerialPortAsync(string port, int baudrate, int timeout, int progressTimeout, IProgress<object> progress);
        Task WriteFile(string filePath, CancellationToken cancellationToken, IProgress<int> progressInPercent);
        Task WriteCharacter(char command, CancellationToken cancellationToken);
        Task WriteLine(string line, CancellationToken cancellationToken);
    }
}