using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Utils
{
    public class CircularByteBuffer
    {
        private byte[] _buffer;
        private int _indexWriteAndRead;

        public int Size { get; }
        public byte InitByte { get; }
        public string AsString { get {return Encoding.UTF8.GetString(ReadByteArray()); } }

        public CircularByteBuffer(int size , byte initByte)
        {
            if( size < 1)
            {
                throw new ArgumentOutOfRangeException("size must be greater than one.");
            }

            Size = size;
            InitByte = initByte;
            _buffer = Enumerable.Repeat<byte>(InitByte, Size).ToArray();
            _indexWriteAndRead = 0;
        }

        public CircularByteBuffer(int size, char initChar) : this(size, (byte)initChar) { }

        public void WriteByteArray(byte[] byteArray)
        {
            for (int i = 0; i < byteArray.Length; i++)
            {
                WriteByte(byteArray[i]);
            }
        }

        private void WriteByte(byte b)
        {
            _buffer[_indexWriteAndRead] = b;
            _indexWriteAndRead++;
            if(_indexWriteAndRead == Size)
            {
                _indexWriteAndRead = 0;
            }
        }

        public byte[] ReadByteArray()
        {
            byte[] bufferFromStart = new byte[Size];
            int start = _indexWriteAndRead;
            for (int i = 0; i < Size; i++)
            {
                bufferFromStart[i] = _buffer[start];
                start++;
                if(start == Size)
                {
                    start = 0;
                }
            }
            return bufferFromStart;
        }

        public void WriteString(string s)
        {
            WriteByteArray(Encoding.UTF8.GetBytes(s));
        }

        public void Reset()
        {
            _indexWriteAndRead = 0;
            for (int i = 0; i < Size; i++)
            {
                WriteByte(InitByte);
            }
        }
    }
}
