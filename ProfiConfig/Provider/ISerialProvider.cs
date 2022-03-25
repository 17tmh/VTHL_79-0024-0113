using System;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.Provider
{
    public interface ISerialProvider
    {
        Task Open(string port, int baudrate, int timeout, int progressInterval, IProgress<object> onProgress);
        Task<bool> TryClose();
        Task Read(Action<byte[]> onDataReceived);
        Task WriteFile(string filePath, CancellationToken token, IProgress<int> progressInPercent);
        Task WriteCharacter(char command, CancellationToken token);
        Task WriteLine(string line, CancellationToken token);
    }
}