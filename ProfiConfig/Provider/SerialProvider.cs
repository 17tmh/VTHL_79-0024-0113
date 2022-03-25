using System;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ProfiConfig.Utils;

namespace ProfiConfig.Provider
{
    public class SerialProvider : ISerialProvider
    {
        /// <summary>
        /// Important background:
        /// https://www.sparxeng.com/blog/software/must-use-net-system-io-ports-serialport
        /// </summary>
        private SerialPort _serialPort = new SerialPort();

        private object _openLock = new object();
        private CancellationTokenSource _ctsOpen = new CancellationTokenSource();
        private TaskCompletionSource _tcsOpen = new TaskCompletionSource();

        private object _readingLock = new object();
        private CancellationTokenSource _ctsReading = new CancellationTokenSource();
        private TaskCompletionSource _tcsReading = new TaskCompletionSource();

        public SerialProvider()
        {
            Debug.Assert(_serialPort.IsOpen == false);

            _ctsOpen.Dispose();
            _tcsOpen.TrySetResult();
            _ctsReading.Dispose();
            _tcsReading.TrySetResult();
        }

        public async Task Open(string port, int baudrate, int timeout, int progressInterval, IProgress<object> onProgress)
        {
            Debug.Assert(_serialPort.IsOpen == false);

            lock (_openLock)
            {
                _ctsOpen = new CancellationTokenSource();
                _tcsOpen = new TaskCompletionSource();
            }

            _serialPort = new SerialPort(port, baudrate);

            using var timeoutCts = new CancellationTokenSource(timeout);
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(_ctsOpen.Token, timeoutCts.Token);

            try
            {
                linkedCts.Token.ThrowIfCancellationRequested();
                var openTask = Task.Run(() => _serialPort.Open()).CancelAwait(linkedCts.Token);
                var progressTask = Task.Delay(progressInterval, linkedCts.Token);

                while (progressTask == await Task.WhenAny(openTask, progressTask))
                {
                    onProgress?.Report(null);
                    progressTask = Task.Delay(progressInterval);
                }

                await openTask;
            }
            catch (CanceledAwaitException ex)
            {
                Debug.Assert(ex.Token == linkedCts.Token);
                if (timeoutCts.IsCancellationRequested)
                    throw new TimeoutException();
                else if (_ctsOpen.IsCancellationRequested)
                    throw;
            }
            finally
            {
                lock (_openLock)
                {
                    _ctsOpen.Dispose();
                    _tcsOpen.TrySetResult();
                }
            }
        }

        public async Task Read(Action<byte[]> onDataReceived)
        {
            lock (_readingLock)
            {
                _ctsReading = new CancellationTokenSource();
                _tcsReading = new TaskCompletionSource();
            }

            int maxSize = 32;
            var buffer = new byte[maxSize];

            try
            {
                while (true)
                {
                    int size = await _serialPort.BaseStream.ReadAsync(buffer, 0, maxSize, _ctsReading.Token).CancelAwait(_ctsReading.Token);
                    onDataReceived?.Invoke(buffer.SubArray(0, size));
                }
            }
            finally
            {
                lock (_readingLock)
                {
                    _ctsReading.Dispose();
                    _tcsReading.TrySetResult();
                }
            }

        }

        public async Task<bool> TryClose()
        {
            if (await TryCancelOpen())
            {
                return false;
            }

            if(_serialPort.IsOpen)
            {
                await TryCancelReading();
                _serialPort.Close();
                return true;
            }

            return false;
        }

        private async Task<bool> TryCancelOpen()
        {
            lock (_openLock)
            {
                if (_tcsOpen.Task.IsCompleted)
                {
                    return false;
                }
                else
                {
                    _ctsOpen.Cancel();
                }
            }
            await _tcsOpen.Task;
            return true;
        }

        private async Task<bool> TryCancelReading()
        {
            lock (_readingLock)
            {
                if (_tcsReading.Task.IsCompleted)
                {
                    return false;
                }
                else
                {
                    _ctsReading.Cancel();
                }
            }
            await _tcsReading.Task;
            return true;
        }

        public async Task WriteFile(string filePath, CancellationToken token, IProgress<int> onProgressInPercent)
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
                    onProgressInPercent?.Report(nextProgessReportThreshold);
                    nextProgessReportThreshold += 10;
                }
            }
        }

        public async Task WriteCharacter(char character, CancellationToken token)
        {
            await Task.Run(() => _serialPort.Write(Encoding.UTF8.GetBytes(character + "\r\n"), 0, 3)).CancelAwait(token);
        }

        public async Task WriteLine(string line, CancellationToken token)
        {
            await Task.Run(() => _serialPort.Write(Encoding.UTF8.GetBytes(line + "\r\n"), 0, line.Length + 2)).CancelAwait(token);
        }
    }
}
