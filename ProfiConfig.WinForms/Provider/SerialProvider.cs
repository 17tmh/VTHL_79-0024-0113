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
    public class SerialProvider : ISerialProvider
    {
        private const int ReadBufferSize = 2048;

        /// <summary>
        /// Important background on SerialPort class.
        /// https://www.sparxeng.com/blog/software/must-use-net-system-io-ports-serialport
        /// </summary>
        private SerialPort _serialPort = new();

        private readonly object _openLock = new();
        private CancellationTokenSource _ctsOpen = new();
        private TaskCompletionSource _tcsOpen = new();

        private readonly object _readingLock = new();
        private CancellationTokenSource _ctsReading = new();
        private TaskCompletionSource _tcsReading = new();

        public SerialProvider()
        {
            Debug.Assert(!_serialPort.IsOpen);
            _ctsOpen.Dispose();
            _tcsOpen.TrySetResult();
            _ctsReading.Dispose();
            _tcsReading.TrySetResult();
        }

        public async Task Open(string port, int baudrate, int timeout, int progressInterval, IProgress<object> onProgress)
        {
            if (_serialPort.IsOpen)
                throw new InvalidOperationException("Calling open() is not possible if the SerialProvider object already has an open port.");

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

        public async Task<bool> TryCancelReading()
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

        public async Task WriteLine(string line, CancellationToken token)
        {
            await Task.Run(() =>
                    _serialPort.Write(Encoding.UTF8.GetBytes(line + "\r\n"), 0, line.Length + 2),
                    CancellationToken.None).CancelAwait(token);
        }
    }
}
