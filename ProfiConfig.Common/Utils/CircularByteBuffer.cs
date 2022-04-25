using System.Text;

namespace ProfiConfig.Common.Utils
{
    public class CircularByteBuffer : ICircularByteBuffer
    {
        private byte[] _buffer = Array.Empty<byte>();
        private int _indexWriteAndRead;

        public int Size { get; }
        public byte InitValue { get; }
        public byte[] ContentAsByteArray { get => Read(); }
        public string ContentAsString { get => Encoding.UTF8.GetString(Read()); }

        public CircularByteBuffer(int size, byte initValue)
        {
            if (size < 1)
                throw new ArgumentOutOfRangeException(nameof(size), "Must be greater than zero.");

            Size = size;
            InitValue = initValue;
            Reset();
        }

        public CircularByteBuffer(int size, char initChar) : this(size, (byte)initChar) { }

        private byte[] Read()
        {
            byte[] result = new byte[Size];
            int readIndex = _indexWriteAndRead;
            for (int i = 0; i < Size; i++)
            {
                result[i] = _buffer[readIndex];
                readIndex = Inc(readIndex);
            }
            return result;
        }

        public void Write(string s)
        {
            Write(Encoding.UTF8.GetBytes(s));
        }

        public void Write(byte[] byteArray)
        {
            for (int i = 0; i < byteArray.Length; i++)
            {
                Write(byteArray[i]);
            }
        }

        public void Write(byte b)
        {
            _buffer[_indexWriteAndRead] = b;
            _indexWriteAndRead = Inc(_indexWriteAndRead);
        }

        public void Reset()
        {
            _buffer = Enumerable.Repeat(InitValue, Size).ToArray();
            _indexWriteAndRead = 0;
        }

        private int Inc(int index)
        {
            return (index + 1) % Size;

            //index++;
            //if (index == Size)
            //{
            //    index = 0;
            //}
            //return index;
        }
    }
}
