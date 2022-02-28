using ProfiConfig.Utils;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.BusinessLogic
{
    public class SerialProvider
    {
        const int Tps1Baudrate = 115200;

        private SerialPort _serialPort;
        private CircularByteBuffer _circularByteBuffer = new CircularByteBuffer(_circularByteBufferSize, '-');
        static private int _circularByteBufferSize = 20;
        static private string onlyDots = new string('.', _circularByteBufferSize);



    }
}
