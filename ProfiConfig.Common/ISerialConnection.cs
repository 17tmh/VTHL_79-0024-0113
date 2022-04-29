namespace ProfiConfig.Common
{
    public interface ISerialConnection
    {
        Task Open(string port, int baudrate, int timeout, int progressInterval, IProgress<object> onProgress);

        Task<bool> TryCancelOpen();
        Task<bool> TryCancelReading();
        Task<bool> TryClose(int timeout);

        Task Read(Action<byte[]> onDataReceived);
        Task WriteFile(string filePath, IProgress<int> next10Percent, CancellationToken token);
        Task WriteLine(string line, CancellationToken token);
    }
}