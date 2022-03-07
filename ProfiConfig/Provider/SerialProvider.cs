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
        private const int _tps1Baudrate = 115200;
        private const int progressTimeout = 300;

        private SerialPort _serialPort;
        //private ITps1UartParser _tps1UartParser;
        private CancellationTokenSource _ctsCleanUp;
        private bool IsTryingToOpenSerialPort { get { return _ctsCleanUp != null; } }
        private bool HasOpenSerialPort { get {return _serialPort != null && _serialPort.IsOpen; } }

        public string Data { get; private set; }
        public event EventHandler DataReceived;

        public SerialProvider()
        {
            EventAggregator.Instance.Subscribe<ExitEvent>(_ => CleanUp());
        }

        public async Task OpenSerialPortAsync(string port, int timeout, IProgress<object> p)
        {
            try
            {
                _serialPort = new SerialPort(port, _tps1Baudrate);
                _ctsCleanUp = new CancellationTokenSource();

                using (CancellationTokenSource ctsTimeout = new CancellationTokenSource(timeout))
                using (CancellationTokenSource linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
                    _ctsCleanUp.Token, ctsTimeout.Token))
                {
                    try
                    {
                        var openTask = Task.Run(() => _serialPort.Open()).WithCancellation(linkedCts.Token);
                        var progressTask = Task.Delay(progressTimeout);

                        while (true)
                        {
                            var firstFinished = await Task.WhenAny(openTask, progressTask);
                            if (firstFinished == progressTask)
                            {
                                p?.Report(null);
                                progressTask = Task.Delay(progressTimeout);
                            }
                            else
                            {
                                Debug.Assert(firstFinished == openTask);
                                await openTask;
                                break;
                            }
                        }

                        _serialPort.DataReceived += OnDataReceived;
                        _serialPort.ErrorReceived += OnErrorReceived;
                    }
                    catch(OperationCanceledException)
                    {
                        if (ctsTimeout.IsCancellationRequested)
                            throw new TimeoutException();
                        if (_ctsCleanUp.IsCancellationRequested)
                            throw;
                    }

                    catch (Exception)
                    {
                        throw;
                    }
                }
            }
            catch (Exception)
            {
                _serialPort.Dispose();
                _serialPort = null;
                throw;
            }
            finally
            {
                _ctsCleanUp.Dispose();
                _ctsCleanUp = null;
            }
        }

        private void OnErrorReceived(object sender, SerialErrorReceivedEventArgs e)
        {
            EventAggregator.Instance.Publish(new LogInfoEvent($"Serial error: {e.EventType}."));
        }

        private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string Data = _serialPort.ReadExisting();
            EventAggregator.Instance.Publish(new LogTp1UartEvent(Data.Replace("\n\r", "\r\n")));
            DataReceived?.Invoke(this, EventArgs.Empty);

            //_tps1UartParser.Feed(data);
            //Tps1ParsingResult = _tps1UartParser.Parse();
            //if(Tps1ParsingResult != Tps1UartParser.ParsingResult.None)
            //{
            //    DataReceived?.Invoke(this, EventArgs.Empty);
            //}
        }

        public void CleanUp()
        {
            if(IsTryingToOpenSerialPort)
            {
                _ctsCleanUp.Cancel();
            }
            else
            {
                if (HasOpenSerialPort)
                {
                    //Debug.Assert(_tps1UartParser != null);
                    _serialPort.Close();
                    _serialPort.Dispose();
                    _serialPort = null;
                    //_tps1UartParser = null;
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
