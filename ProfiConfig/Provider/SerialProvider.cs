using ProfiConfig.Events;
using ProfiConfig.Utils;
using System;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.Provider
{
    public class SerialProvider : ISerialProvider
    {
        const int Tps1Baudrate = 115200;
        static private int _circularByteBufferSize = 20;
        static private string onlyDots = new string('.', _circularByteBufferSize);

        private SerialPort _serialPort;
        private CircularByteBuffer _circularByteBuffer;

        public SerialProvider()
        {
            EventAggregator.Instance.Subscribe<ExitEvent>(_ => CloseSerialPort());
        }

        public async Task OpenSerialPortAsync(string port, CancellationToken cancellationToken,
            Action<string> OnDataReceived, Action<SerialError> OnErrorReceived, IProgress<object> p)
        {
            _serialPort = new SerialPort(port, Tps1Baudrate);
            _circularByteBuffer = new CircularByteBuffer(_circularByteBufferSize, '-');

            //var mainTask = Task.Run(() => _serialPort.Open()).WithCancellation(cancellationToken);
            var mainTask = Task.Run(() => _serialPort.Open());
            var progressTask = Task.Delay(100);

            // Task.WhenAny does NOT rethrow exceptions from the individual tasks (unlike Task.WhenAll).
            while (progressTask == await Task.WhenAny(mainTask, progressTask))
            {
                p?.Report(null);
                progressTask = Task.Delay(200);
            }

            // Catch possible exception from _serialPort.Open here!
            await mainTask;

            if(OnDataReceived != null)
            {
                _serialPort.DataReceived += (_, _) => OnDataReceived(_serialPort.ReadExisting());
            }
            
            if(OnErrorReceived != null)
            {
                _serialPort.ErrorReceived += (_, ea) => OnErrorReceived(ea.EventType);
            }

            EventAggregator.Instance.Publish(new SerialPortOpenedEvent(port));
        }

        public void CloseSerialPort()
        {
            if(_serialPort != null)
            {
                _serialPort.Close();
                _serialPort.Dispose();
                _serialPort = null;
                _circularByteBuffer = null;
                EventAggregator.Instance.Publish(new SerialPortClosedEvent());
            }
        }

        public async Task DownloadFileAsync(string filePath, CancellationToken cancellationToken, IProgress<int> progressInPercent)
        {
            var lines = await File.ReadAllLinesAsync(filePath, cancellationToken);
            int counter = 0;
            int nextProgessReportThreshold = 10;
            foreach (var line in lines)
            {
                await WriteLineAsync(line, cancellationToken);
                counter++;
                if (100 * counter / lines.Length >= nextProgessReportThreshold)
                {
                    progressInPercent.Report(nextProgessReportThreshold);
                    nextProgessReportThreshold += 10;
                }
            }
        }

        public async Task PerformMotorolaSrecFileDownload(CancellationToken cancellationToken)
        {
            await WriteCommandAsync('s', cancellationToken);
        }

        public async Task StartDownloadedProgram(CancellationToken cancellationToken)
        {
            await WriteCommandAsync('g', cancellationToken);
        }

        /// <summary>
        /// s:   Perform Motorola SREC File download
        /// g:   Start downloaded program
        /// r:   Wait for Bootmode & perform softreset
        /// t:   Perform hex dump of Target image
        /// u:   Perform hex dump of Updater image
        /// h:   Help function to show input options
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        private async Task WriteCommandAsync(char command, CancellationToken cancellationToken)
        {
            await Task.Run(() => _serialPort.Write(
                Encoding.UTF8.GetBytes(command + "\r\n"), 0, 3)).WithCancellation(cancellationToken);
        }

        private async Task WriteLineAsync(string line, CancellationToken cancellationToken)
        {
            await Task.Run(() => _serialPort.Write(
                Encoding.UTF8.GetBytes(line + "\r\n"), 0, line.Length + 2)).WithCancellation(cancellationToken);
        }

    }
}
