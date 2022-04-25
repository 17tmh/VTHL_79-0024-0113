namespace ProfiConfig.Common.Utils
{
    public interface ICircularByteBuffer
    {
        byte[] ContentAsByteArray { get; }
        string ContentAsString { get; }
        byte InitValue { get; }
        int Size { get; }

        void Reset();
        void Write(byte b);
        void Write(byte[] byteArray);
        void Write(string s);
    }
}