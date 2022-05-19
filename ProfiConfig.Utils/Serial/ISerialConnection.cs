namespace ProfiConfig.Utils.Serial
{
    public interface ISerialConnection
    {
        string[] AvailablePorts { get; }
        bool CanOpen { get; }
        bool IsOpen { get; }

        Task Open(string port, int baudrate, int progressInterval, IProgress<object> progress);
        Task Read(Action<byte[]> dataReceived);
        Task<bool> TryCancelOpen();
        Task<bool> TryCancelRead();
        Task<bool> TryClose(int timeout);
        Task WriteFile(string filePath, IProgress<int>? next10Percent, CancellationToken token);
        Task WriteLine(string line, CancellationToken token);
    }
}