using System;
using System.Linq;
using System.Text;

namespace ProfiConfig.Utils
{
    public class CircularByteBuffer : ICircularByteBuffer
    {
        private byte[] _buffer;
        private int _indexWriteAndRead;

        public int Size { get; }
        public byte InitValue { get; }
        public byte[] ContentAsByteArray { get { return Read(); } }
        public string ContentAsString { get { return Encoding.UTF8.GetString(Read()); } }

        public CircularByteBuffer(int size, byte initValue)
        {
            if (size < 1)
            {
                throw new ArgumentOutOfRangeException("Argument \"size\" must be greater than one.");
            }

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
                readIndex = GetNext(readIndex);
            }
            return result;
        }

        public void WriteString(string s)
        {
            WriteByteArray(Encoding.UTF8.GetBytes(s));
        }

        public void WriteByteArray(byte[] byteArray)
        {
            for (int i = 0; i < byteArray.Length; i++)
            {
                WriteByte(byteArray[i]);
            }
        }

        public void WriteByte(byte b)
        {
            _buffer[_indexWriteAndRead] = b;
            _indexWriteAndRead = GetNext(_indexWriteAndRead);
        }

        public void Reset()
        {
            _buffer = Enumerable.Repeat(InitValue, Size).ToArray();
            _indexWriteAndRead = 0;
        }

        private int GetNext(int index)
        {
            index++;
            if (index == Size)
            {
                index = 0;
            }
            return index;
        }
    }
}
