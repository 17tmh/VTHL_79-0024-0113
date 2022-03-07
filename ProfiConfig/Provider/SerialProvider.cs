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

            var timeoutCts = new CancellationTokenSource(timeout);
            var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(_ctsCancelFromCleanUp.Token, timeoutCts.Token);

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

                if (ex is OperationCanceledException && timeoutCts.IsCancellationRequested)
                    throw new TimeoutException();
                else
                    throw;
            }
            finally
            {
                _ctsCancelFromCleanUp.Dispose();
                _ctsCancelFromCleanUp = null;

                timeoutCts.Dispose();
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

        public async Task WriteFileAsync(string filePath, CancellationToken token, IProgress<int> progressInPercent)
        {
            var lines = await File.ReadAllLinesAsync(filePath, token);
            int counter = 0;
            int nextProgessReportThreshold = 10;
            foreach (var line in lines)
            {
                await WriteLineAsync(line, token);
                counter++;
                if (100 * counter / lines.Length >= nextProgessReportThreshold)
                {
                    progressInPercent?.Report(nextProgessReportThreshold);
                    nextProgessReportThreshold += 10;
                }
            }
        }

        public async Task WriteCharacterAsync(char command, CancellationToken token)
        {
            await Task.Run(() => _serialPort.Write(
                Encoding.UTF8.GetBytes(command + "\r\n"), 0, 3)).WithCancellation(token);
        }

        public async Task WriteLineAsync(string line, CancellationToken token)
        {
            await Task.Run(() => _serialPort.Write(
                Encoding.UTF8.GetBytes(line + "\r\n"), 0, line.Length + 2)).WithCancellation(token);
        }
    }
}
