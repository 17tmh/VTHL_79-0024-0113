using ProfiConfig.Events;
using ProfiConfig.Utils;
using System;
using System.Diagnostics;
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
        private const int _tps1Baudrate = 115200;
        private const int _circularByteBufferSize = 20;
        private const int progressTimeout = 300;
        private static readonly string onlyDots = new string('.', _circularByteBufferSize);

        private SerialPort _serialPort;
        private CircularByteBuffer _circularByteBuffer;
        private CancellationTokenSource _ctsOpen;
        private bool IsTryingToOpenSerialPort { get { return _ctsOpen != null; } }
        private bool HasOpenSerialPort { get {return _serialPort != null && _serialPort.IsOpen; } }

        public SerialProvider()
        {
            EventAggregator.Instance.Subscribe<ExitEvent>(_ => CleanUp());
        }

        public async Task OpenSerialPortAsync(string port, int timeout, IProgress<object> p)
        {
            try
            {
                _serialPort = new SerialPort(port, _tps1Baudrate);
                _circularByteBuffer = new CircularByteBuffer(_circularByteBufferSize, '-');
                _ctsOpen = new CancellationTokenSource();
                var openTask = Task.Run(() => _serialPort.Open()).WithCancellation(_ctsOpen.Token);
                var progressTask = Task.Delay(progressTimeout);
                var timeoutTask = Task.Delay(timeout);

                while (true)
                {
                    var firstFinished = await Task.WhenAny(openTask, progressTask, timeoutTask);
                    if(firstFinished == progressTask)
                    {
                        p?.Report(null);
                        progressTask = Task.Delay(progressTimeout);
                    }
                    else if(firstFinished == timeoutTask)
                    {
                        _ctsOpen.Cancel();
                    }
                    else
                    {
                        Debug.Assert(firstFinished == openTask);
                        await openTask; // Catch possible exception from openTask
                        break;
                    }
                }

                _serialPort.DataReceived += (_, _) => OnDataReceived();
                _serialPort.ErrorReceived += (_, ea) => OnErrorReceived(ea.EventType);
                EventAggregator.Instance.Publish(new SerialPortOpenedEvent(port));
            }
            catch (Exception ex)
            {
                _serialPort.Dispose();
                _serialPort = null;
                _circularByteBuffer = null;
                EventAggregator.Instance.Publish(new LogInfoEvent(GetExceptionMessage(ex)));
                throw;
            }
            finally
            {
                _ctsOpen.Dispose();
                _ctsOpen = null;
            }
        }

        private static string GetExceptionMessage(Exception ex)
        {
            if (ex is UnauthorizedAccessException)
            {
                return "Serial port is already open.";
            }
            else if (ex is IOException)
            {
                return "Serial port IOException.";
            }
            else if (ex is OperationCanceledException)
            {
                return ex.Message;
            }
            else
            {
                return ex.Message;
            }
        }

        public void CleanUp()
        {
            if(IsTryingToOpenSerialPort)
            {
                _ctsOpen.Cancel();
            }
            else
            {
                if (HasOpenSerialPort)
                {
                    Debug.Assert(_circularByteBuffer != null);
                    _serialPort.Close();
                    _serialPort.Dispose();
                    _serialPort = null;
                    _circularByteBuffer = null;
                    EventAggregator.Instance.Publish(new SerialPortClosedEvent());
                }
            }
        }

        private void OnErrorReceived(SerialError error)
        {
            EventAggregator.Instance.Publish(new LogInfoEvent($"Serial error: {error}."));
        }

        private void OnDataReceived()
        {
            string data = _serialPort.ReadExisting();
            EventAggregator.Instance.Publish(new LogTp1UartEvent(data.Replace("\n\r", "\r\n")));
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
