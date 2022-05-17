using ProfiConfig.Utils.Exceptions;
using ProfiConfig.Utils.ExtensionMethods;
using System.Diagnostics;
using System.IO.Ports;
using System.Text;

namespace ProfiConfig.Utils.Serial
{
    public class SerialConnection : ISerialConnection
    {
        //Important background on the SerialPort class.
        // https://www.sparxeng.com/blog/software/must-use-net-system-io-ports-serialport
        private readonly SerialPort _serialPort = new();
        private const int ReadBufferSize = 2048;

        private readonly object _openLock = new();
        private CancellationTokenSource _ctsOpen = new();
        private TaskCompletionSource _tcsOpen = new();
        private bool OpenIsOngoing { get => !_tcsOpen.Task.IsCompleted; }

        private readonly object _readingLock = new();
        private CancellationTokenSource _ctsRead = new();
        private TaskCompletionSource _tcsRead = new();
        private bool ReadIsOngoing { get => !_tcsRead.Task.IsCompleted; }

        public string[] AvailablePorts { get => SerialPort.GetPortNames(); }
        public bool IsOpen { get => _serialPort.IsOpen; }
        public bool CanOpen { get => !(IsOpen || OpenIsOngoing); }

        public SerialConnection()
        {
            _ctsOpen.Dispose();
            _tcsOpen.SetResult();
            _ctsRead.Dispose();
            _tcsRead.SetResult();
        }

        public async Task Open(string port, int baudrate, int progressInterval, IProgress<object> progress)
        {
            if (!CanOpen)
                throw new InvalidOperationException();

            try
            {
                lock (_openLock)
                {
                    _ctsOpen = new CancellationTokenSource();
                    _tcsOpen = new TaskCompletionSource();
                }

                _serialPort.PortName = port;
                _serialPort.BaudRate = baudrate;

                var openTask = Task.Run(() => _serialPort.Open()).CancelAwait(_ctsOpen.Token);
                var progressTask = Task.Delay(progressInterval);

                while (progressTask == await Task.WhenAny(openTask, progressTask))
                {
                    if (openTask.IsCompleted)
                        break;

                    progress?.Report(new());
                    progressTask = Task.Delay(progressInterval);
                }

                await openTask;
            }
            catch (CanceledAwaitException ex)
            {
                _ = ex.Task.ContinueWith(t => Debug.WriteLine(t.GetCompletedMessage()));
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

        public async Task Read(Action<byte[]> dataReceived)
        {
            if (!IsOpen || OpenIsOngoing || ReadIsOngoing)
                throw new InvalidOperationException();

            try
            {
                lock (_readingLock)
                {
                    _ctsRead = new CancellationTokenSource();
                    _tcsRead = new TaskCompletionSource();
                }
                var buffer = new byte[ReadBufferSize];
                while (true)
                {
                    int size = await _serialPort.BaseStream.ReadAsync(buffer,
                                                                      0,
                                                                      ReadBufferSize,
                                                                      CancellationToken.None).CancelAwait(_ctsRead.Token);
                    if (size > 0)
                        dataReceived?.Invoke(buffer.SubArray(0, size));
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
            if (IsOpen)
            {
                try
                {
                    var ctsTimeout = new CancellationTokenSource(timeout);
                    await Task.Run(() => _serialPort.Close()).CancelAwait(ctsTimeout.Token);
                    return true;
                }
                catch (CanceledAwaitException ex)
                {
                    _ = ex.Task.ContinueWith(t => Debug.WriteLine(t.GetCompletedMessage()));
                    throw new TimeoutException($"Timeout when trying to close serial connection on port {_serialPort.PortName}.\n\r" +
                                               $"Probably a wrong port was selected in the first place.\n\r\n\r" +
                                               $"This indicates a serious error.");
                }
            }
            return false;
        }

        public async Task<bool> TryCancelOpen()
        {
            if (OpenIsOngoing)
            {
                lock (_openLock)
                {
                    _ctsOpen.Cancel();
                }
                await _tcsOpen.Task;
                return true;
            }
            return false;
        }

        public async Task<bool> TryCancelRead()
        {
            if (ReadIsOngoing)
            {
                lock (_readingLock)
                {
                    _ctsRead.Cancel();
                }
                await _tcsRead.Task;
                return true;
            }
            return false;
        }

        public async Task WriteFile(string filePath, IProgress<int> next10Percent, CancellationToken token)
        {
            var lines = await File.ReadAllLinesAsync(filePath, CancellationToken.None);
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
