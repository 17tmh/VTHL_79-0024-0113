using ProfiConfig.Events;
using ProfiConfig.Exceptions;
using ProfiConfig.StateMachine;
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
        private const int progressTimeout = 300;

        private IConfigStateMachine _configStateMachine;

        private SerialPort _serialPort;
        private ITps1UartParser _tps1UartParser;
        private CancellationTokenSource _ctsOpen;
        private bool IsTryingToOpenSerialPort { get { return _ctsOpen != null; } }
        private bool HasOpenSerialPort { get {return _serialPort != null && _serialPort.IsOpen; } }

        public SerialProvider(IConfigStateMachine configStateMachine)
        {
            _configStateMachine = configStateMachine;
            EventAggregator.Instance.Subscribe<ExitEvent>(_ => CleanUp());
        }

        public async Task OpenSerialPortAsync(string port, int timeout, IProgress<object> p)
        {
            try
            {
                _serialPort = new SerialPort(port, _tps1Baudrate);
                _tps1UartParser = new Tps1UartParser();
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

                _serialPort.DataReceived += OnDataReceived;
                _serialPort.ErrorReceived += OnErrorReceived;
            }
            catch (Exception)
            {
                _serialPort.Dispose();
                _serialPort = null;
                _tps1UartParser = null;
                throw;
            }
            finally
            {
                _ctsOpen.Dispose();
                _ctsOpen = null;
            }
        }

        private void OnErrorReceived(object sender, SerialErrorReceivedEventArgs e)
        {
            EventAggregator.Instance.Publish(new LogInfoEvent($"Serial error: {e.EventType}."));
        }

        private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string data = _serialPort.ReadExisting();
            EventAggregator.Instance.Publish(new LogTp1UartEvent(data.Replace("\n\r", "\r\n")));

            _tps1UartParser.Feed(data);
            switch (_tps1UartParser.Result)
            {
                case Tps1UartParser.ParsingResult.None:
                    break;
                case Tps1UartParser.ParsingResult.Tps1ExpectsCommand:
                    _configStateMachine.Fire(ConfigStateMachine.Event.Tps1ExpectsCommand);
                    break;
                case Tps1UartParser.ParsingResult.Tps1ShowsDownloadProgress:
                    _configStateMachine.Fire(ConfigStateMachine.Event.Tps1ShowsDownloadProgress);
                    break;
                case Tps1UartParser.ParsingResult.Tps1ExpectsConfiguration:
                    _configStateMachine.Fire(ConfigStateMachine.Event.Tps1ExpectsConfiguration);
                    break;
                case Tps1UartParser.ParsingResult.Tps1ExpectsUpdaterImage:
                    _configStateMachine.Fire(ConfigStateMachine.Event.Tps1ExpectsUpdaterImage);
                    break;
                case Tps1UartParser.ParsingResult.Tps1ExpectsTargetImage:
                    _configStateMachine.Fire(ConfigStateMachine.Event.Tps1ExpectsTargetImage);
                    break;
                case Tps1UartParser.ParsingResult.Tps1ShowsSuccessfulConfiguration:
                    _configStateMachine.Fire(ConfigStateMachine.Event.Tps1ShowsSuccessfulConfiguration);
                    break;
                default:
                    throw new ReachedUnreachableCodeException();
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
                    Debug.Assert(_tps1UartParser != null);
                    _serialPort.Close();
                    _serialPort.Dispose();
                    _serialPort = null;
                    _tps1UartParser = null;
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
