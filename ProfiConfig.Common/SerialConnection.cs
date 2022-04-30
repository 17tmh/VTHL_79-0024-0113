using ProfiConfig.Common.Exceptions;
using ProfiConfig.Common.Utils;
using System.Diagnostics;
using System.IO.Ports;
using System.Text;

namespace ProfiConfig.Common
{
    public class SerialConnection : ISerialConnection
    {
        private const int ReadBufferSize = 2048;

        /// <summary>
        /// Important background on SerialPort class.
        /// https://www.sparxeng.com/blog/software/must-use-net-system-io-ports-serialport
        /// </summary>
        private readonly SerialPort _serialPort = new();

        private readonly object _openLock = new();
        private CancellationTokenSource _ctsOpen = new();
        private TaskCompletionSource _tcsOpen = new();

        private readonly object _readingLock = new();
        private CancellationTokenSource _ctsRead = new();
        private TaskCompletionSource _tcsRead = new();


        public bool IsOpen => _serialPort.IsOpen;
        public bool OpenIsOngoing => !_tcsOpen.Task.IsCompleted;
        public bool ReadIsOngoing => !_tcsRead.Task.IsCompleted;
        public string[] AvailablePorts => SerialPort.GetPortNames();

        public SerialConnection()
        {
            _ctsOpen.Dispose();
            _tcsOpen.SetResult();
            _ctsRead.Dispose();
            _tcsRead.SetResult();
        }

        public async Task Open(string port, int baudrate, int timeout, int progressInterval, IProgress<object> onProgress)
        {
            if (IsOpen)
                throw new InvalidOperationException("Calling open() is not allowed if the underlying port is already open.");

            lock (_openLock)
            {
                _ctsOpen = new CancellationTokenSource();
                _tcsOpen = new TaskCompletionSource();
            }

            _serialPort.PortName = port;
            _serialPort.BaudRate = baudrate;

            using var timeoutCts = new CancellationTokenSource(timeout);
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(_ctsOpen.Token, timeoutCts.Token);

            try
            {
                var openTask = Task.Run(() => _serialPort.Open()).CancelAwait(linkedCts.Token);
                var progressTask = Task.Delay(progressInterval);

                while (progressTask == await Task.WhenAny(openTask, progressTask))
                {
                    if (openTask.IsCompleted)
                        break;

                    onProgress?.Report(new());
                    progressTask = Task.Delay(progressInterval);
                }

                await openTask;
            }
            catch (CanceledAwaitException ex)
            {
                _ = ex.Task.ContinueWith(t => Debug.WriteLine(t.GetCompletedMessage()));

                if (timeoutCts.IsCancellationRequested)
                    throw new TimeoutException();
                else
                    throw;
            }
            finally
            {
                lock (_openLock)
                {
                    _ctsOpen.Dispose();
                    _tcsOpen.SetResult();
                }
            }
        }

        public async Task Read(Action<byte[]> onDataReceived)
        {
            lock (_readingLock)
            {
                _ctsRead = new CancellationTokenSource();
                _tcsRead = new TaskCompletionSource();
            }

            var buffer = new byte[ReadBufferSize];

            try
            {
                while (true)
                {
                    int size = await _serialPort.BaseStream.ReadAsync(buffer, 0, ReadBufferSize, CancellationToken.None).CancelAwait(_ctsRead.Token);
                    if (size > 0)
                    {
                        onDataReceived?.Invoke(buffer.SubArray(0, size));
                    }
                }
            }
            catch (CanceledAwaitException ex)
            {
                // The task from calling ReadAsync() (in ex.Task) will return when disposing
                // the BaseStreamm, which appears to be equivalent to closing the serial port.
                _ = ex.Task.ContinueWith(task =>
                {
                    Debug.WriteLine(task.GetCompletedMessage());
                    Debug.Assert(task.IsCanceled);
                });
            }
            finally
            {
                lock (_readingLock)
                {
                    _ctsRead.Dispose();
                    _tcsRead.SetResult();
                }
            }
        }

        public async Task<bool> TryClose(int timeout)
        {
            try
            {
                if (IsOpen)
                {
                    await Task.Run(() => _serialPort.Close()).CancelAwait(new CancellationTokenSource(timeout).Token);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (CanceledAwaitException ex)
            {
                _ = ex.Task.ContinueWith(t => Debug.WriteLine(t.GetCompletedMessage()));
                throw new TimeoutException($"Timeout when trying to close serial connection on port {_serialPort.PortName}.\n\r" +
                                           $"Probably a wrong port was selected in the first place.\n\r\n\r" +
                                           $"This indicates a serious error.");
            }
        }

        public async Task<bool> TryCancelOpen()
        {
            lock (_openLock)
            {
                if (OpenIsOngoing)
                {
                    _ctsOpen.Cancel();
                }
                else
                {
                    return false;
                }
            }
            await _tcsOpen.Task;
            return true;
        }

        public async Task<bool> TryCancelReading()
        {
            lock (_readingLock)
            {
                if (ReadIsOngoing)
                {
                    _ctsRead.Cancel();
                }
                else
                {
                    return false;
                }
            }
            await _tcsRead.Task;
            return true;
        }

        public async Task WriteFile(string filePath, IProgress<int> next10Percent, CancellationToken token)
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
                    next10Percent?.Report(nextProgessReportThreshold);
                    nextProgessReportThreshold += 10;
                }
            }
        }

        public async Task WriteLine(string line, CancellationToken token)
        {
            await Task.Run(() => _serialPort.Write(Encoding.UTF8.GetBytes(line + "\r\n"), 0, line.Length + 2),
                           token).CancelAwait(token);
        }
    }
}
