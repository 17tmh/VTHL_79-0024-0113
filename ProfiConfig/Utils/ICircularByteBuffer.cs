namespace ProfiConfig.Utils
{
    public interface ICircularByteBuffer
    {
        byte[] ContentAsByteArray { get; }
        string ContentAsString { get; }
        byte InitValue { get; }
        int Size { get; }

        void Reset();
        void WriteByte(byte b);
        void WriteByteArray(byte[] byteArray);
        void WriteString(string s);
    }
}