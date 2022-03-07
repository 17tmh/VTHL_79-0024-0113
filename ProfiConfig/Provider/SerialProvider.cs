using System;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ProfiConfig.Events;
using ProfiConfig.Utils;

namespace ProfiConfig.Provider
{
    public class SerialProvider : ISerialProvider
    {
        private SerialPort _serialPort;
        private CancellationTokenSource _ctsCancelFromCleanUp;
        private bool IsTryingToOpenSerialPort { get { return _ctsCancelFromCleanUp != null; } }
        private bool HasOpenSerialPort { get {return _serialPort != null && _serialPort.IsOpen; } }

        public string Data { get; private set; }
        public event EventHandler DataReceived;

        public SerialProvider()
        {
            EventAggregator.Instance.Subscribe<ExitEvent>(_ => CleanUp());
        }

        public async Task OpenSerialPortAsync(string port, int baudrate, int timeout, int progressTimeout, IProgress<object> progress)
        {
            _serialPort = new SerialPort(port, baudrate);
            _ctsCancelFromCleanUp = new CancellationTokenSource();

            var ctsTimeout = new CancellationTokenSource(timeout);
            var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(_ctsCancelFromCleanUp.Token, ctsTimeout.Token);

            try
            {
                var openTask = Task.Run(() => _serialPort.Open()).WithCancellation(linkedCts.Token);
                var progressTask = Task.Delay(progressTimeout);

                while(progressTask == await Task.WhenAny(openTask, progressTask))
                {
                    progress?.Report(null);
                    progressTask = Task.Delay(progressTimeout);
                }

                await openTask;

                _serialPort.DataReceived += OnDataReceived;
                _serialPort.ErrorReceived += OnErrorReceived;
            }
            catch (Exception ex )
            {
                _serialPort.Dispose();
                _serialPort = null;

                if (ex is OperationCanceledException && ctsTimeout.IsCancellationRequested)
                    throw new TimeoutException();
                else
                    throw;
            }
            finally
            {
                _ctsCancelFromCleanUp.Dispose();
                _ctsCancelFromCleanUp = null;

                ctsTimeout.Dispose();
                linkedCts.Dispose();
            }
        }

        private void OnErrorReceived(object sender, SerialErrorReceivedEventArgs e)
        {
            EventAggregator.Instance.Publish(new LogInfoEvent($"Serial error: {e.EventType}."));
        }

        private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            Data = _serialPort.ReadExisting();
            EventAggregator.Instance.Publish(new LogTp1UartEvent(Data.Replace("\n\r", "\r\n")));
            DataReceived?.Invoke(this, EventArgs.Empty);
        }

        public void CleanUp()
        {
            if(IsTryingToOpenSerialPort)
            {
                _ctsCancelFromCleanUp.Cancel();
            }
            else
            {
                if (HasOpenSerialPort)
                {
                    _serialPort.Close();
                    _serialPort.Dispose();
                    _serialPort = null;
                    EventAggregator.Instance.Publish(new SerialPortClosedEvent());
                }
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

        public async Task PerformMotorolaSrecFileDownloadAsync(CancellationToken cancellationToken)
        {
            await WriteCommandAsync('s', cancellationToken);
        }

        public async Task StartDownloadedProgramAsync(CancellationToken cancellationToken)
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
