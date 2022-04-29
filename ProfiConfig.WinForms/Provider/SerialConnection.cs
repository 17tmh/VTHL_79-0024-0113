using ProfiConfig.Common.Exceptions;
using ProfiConfig.Common.Utils;
using System;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.Provider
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
        private CancellationTokenSource _ctsReading = new();
        private TaskCompletionSource _tcsReading = new();

        public bool IsOpen => _serialPort.IsOpen;
        public bool OpenIsOngoing => !_tcsOpen.Task.IsCompleted;
        public bool ReadingIsOngoing => !_tcsReading.Task.IsCompleted;
        public SerialConnection()
        {
            _ctsOpen.Dispose();
            _tcsOpen.TrySetResult();
            _ctsReading.Dispose();
            _tcsReading.TrySetResult();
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

                    onProgress?.Report(null);
                    progressTask = Task.Delay(progressInterval);
                }

                await openTask;
            }
            catch (CanceledAwaitException ex)
            {
                _ = ex.Task.ContinueWith(t => Debug.WriteLine(t.GetFaultedMessage()), TaskContinuationOptions.OnlyOnFaulted);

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

            var buffer = new byte[ReadBufferSize];

            try
            {
                while (true)
                {
                    int size = await _serialPort.BaseStream.ReadAsync(buffer, 0, ReadBufferSize, _ctsReading.Token).CancelAwait(_ctsReading.Token);
                    onDataReceived?.Invoke(buffer.SubArray(0, size));
                }
            }
            catch (Exception ex)
            {
                if (!IsExpectedReadException(ex))
                    throw;

                PrintDebugInfo(ex);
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

        private static void PrintDebugInfo(Exception ex)
        {
            Debug.WriteLine("###### User Code Debug Start ######");
            Debug.WriteLine("Exception thrown in SerialProvider.Read():");
            switch (ex)
            {
                case TaskCanceledException:
                    Debug.WriteLine("TaskCanceledException from ReadAsync().");
                    break;
                case CanceledAwaitException:
                    Debug.WriteLine("CanceledAwaitException from CancelAwait().");
                    break;
                default:
                    throw new UnreachableCodeException();
            }
            Debug.WriteLine("###### User Code Debug Stop ######");
        }

        private static bool IsExpectedReadException(Exception ex)
        {
            return ex is TaskCanceledException || ex is CanceledAwaitException;
        }

        public async Task<bool> TryClose(int timeout)
        {
            try
            {
                if (_serialPort.IsOpen)
                {
                    await Task.Run(() => _serialPort.Close()).CancelAwait(new CancellationTokenSource(timeout).Token);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (CanceledAwaitException)
            {
                throw new TimeoutException($"Timeout when trying to close serial port {_serialPort.PortName}.\n\r" +
                                           $"Probably a wrong port was selected in the first place.\n\r\n\r" +
                                           $"This indicates a serious error.\n\r" +
                                           $"The application will be closed!");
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
                if (ReadingIsOngoing)
                {
                    _ctsReading.Cancel();
                }
                else
                {
                    return false;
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

        public async Task WriteLine(string line, CancellationToken token)
        {
            await Task.Run(() => _serialPort.Write(Encoding.UTF8.GetBytes(line + "\r\n"), 0, line.Length + 2),
                           CancellationToken.None).CancelAwait(token);
        }
    }
}
