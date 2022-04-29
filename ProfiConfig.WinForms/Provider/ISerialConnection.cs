using System;
using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.Provider
{
    public interface ISerialConnection
    {
        Task Open(string port, int baudrate, int timeout, int progressInterval, IProgress<object> onProgress);

        Task<bool> TryCancelOpen();
        Task<bool> TryCancelReading();
        Task<bool> TryClose(int timeout);

        Task Read(Action<byte[]> onDataReceived);
        Task WriteFile(string filePath, CancellationToken token, IProgress<int> progressInPercent);
        Task WriteLine(string line, CancellationToken token);
    }
}