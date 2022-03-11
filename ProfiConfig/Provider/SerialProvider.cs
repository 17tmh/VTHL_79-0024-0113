using System;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ProfiConfig.Events;
using ProfiConfig.Utils;

namespace ProfiConfig.Provider
{
    public class SerialProvider : ISerialProvider
    {
        private SerialPort _serialPort = new SerialPort();
        private CancellationTokenSource _ctsCancelOpen = new CancellationTokenSource();

        public SerialProvider()
        {
            _serialPort.Close();
            _ctsCancelOpen.Dispose();
        }

        public async Task Open(string port, int baudrate, int timeout, int progressTimeout, IProgress<object> progress)
        {
            Debug.Assert(_serialPort.IsOpen == false);

            _serialPort = new SerialPort(port, baudrate);
            _ctsCancelOpen = new CancellationTokenSource();

            using var timeoutCts = new CancellationTokenSource(timeout);
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(_ctsCancelOpen.Token, timeoutCts.Token);

            try
            {
                linkedCts.Token.ThrowIfCancellationRequested();
                var openTask = Task.Run(() => _serialPort.Open()).WithCancellation(linkedCts.Token);
                var progressTask = Task.Delay(progressTimeout, linkedCts.Token);

                while (progressTask == await Task.WhenAny(openTask, progressTask))
                {
                    progress?.Report(null);
                    progressTask = Task.Delay(progressTimeout);
                }

                await openTask;

                _serialPort.DataReceived += OnDataReceived;
                _serialPort.ErrorReceived += OnErrorReceived;
            }
            catch (WithCancellationException ex)
            {
                Debug.Assert(ex.CancellationToken == linkedCts.Token);
                if (timeoutCts.IsCancellationRequested)
                    throw new TimeoutException();
                else if (_ctsCancelOpen.IsCancellationRequested)
                    throw;
            }
            finally
            {
                _ctsCancelOpen.Dispose();
            }
        }

        private void OnDataReceived(object sender, SerialDataReceivedEventArgs ea)
        {
            EventAggregator.Instance.Publish(new SerialDataReceivedEvent(_serialPort.ReadExisting()));
        }

        private void OnErrorReceived(object sender, SerialErrorReceivedEventArgs ea)
        {
            EventAggregator.Instance.Publish(new SerialErrorReceivedEvent($"{ea.EventType}"));
        }

        public bool TryClose()
        {
            if (TryCancelOpen() == false)
            {
                if (_serialPort.IsOpen)
                {
                    _serialPort.DataReceived -= OnDataReceived;
                    _serialPort.ErrorReceived -= OnErrorReceived;
                    _serialPort.Close();
                    return true;
                }
            }
            return false;
        }

        private bool TryCancelOpen()
        {
            try
            {
                _ctsCancelOpen.Cancel();
                return true;
            }
            catch (ObjectDisposedException)
            {
                return false;
            }
        }

        public async Task WriteFile(string filePath, CancellationToken token, IProgress<int> progressInPercent)
        {
            var lines = await File.ReadAllLinesAsync(filePath, token);
            int counter = 0;
            int nextProgessReportThreshold = 10;
            foreach (var line in lines)
            {
                await WriteLine(line, token);
                counter++;
                if (100 * counter / lines.Length >= nextProgessReportThreshold)
                {
                    progressInPercent?.Report(nextProgessReportThreshold);
                    nextProgessReportThreshold += 10;
                }
            }
        }

        public async Task WriteCharacter(char command, CancellationToken token)
        {
            await Task.Run(() => _serialPort.Write(
                Encoding.UTF8.GetBytes(command + "\r\n"), 0, 3)).WithCancellation(token);
        }

        public async Task WriteLine(string line, CancellationToken token)
        {
            await Task.Run(() => _serialPort.Write(
                Encoding.UTF8.GetBytes(line + "\r\n"), 0, line.Length + 2)).WithCancellation(token);
        }
    }
}
