using ProfiConfig.Common.Exceptions;
using ProfiConfig.Properties;
using ProfiConfig.Provider;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.Services
{
    public enum Tps1BootLoaderFile
    {
        EraseFlash,
        Starter,
    }

    public class Tps1BootLoaderService : ITps1BootLoaderService
    {
        private readonly ISerialProvider _serialProvider;
        private readonly ITps1SerialParser _tps1SerialParser;

        private readonly string _tps1EraseFlashFilePath;
        private readonly string _tps1StarterFilePath;

        public Tps1BootLoaderService(ISerialProvider serialProvider, ITps1SerialParser tps1SerialParser)
        {
            _serialProvider = serialProvider;
            _tps1SerialParser = tps1SerialParser;

            _tps1EraseFlashFilePath = Resources.ConfigDataDirectory + Resources.Tps1EraseFlashFile;
            _tps1StarterFilePath = Resources.ConfigDataDirectory + Resources.Tps1StarterFile;
        }

        public void ValidateFiles()
        {
            if (!File.Exists(_tps1EraseFlashFilePath))
            {
                throw new FileNotFoundException($"File not found:\r\n" +
                                                $"{_tps1EraseFlashFilePath}\r\n" +
                                                $"Please check your setup!");
            }

            if (!File.Exists(_tps1StarterFilePath))
            {
                throw new FileNotFoundException($"File not found:\r\n" +
                                                $"{_tps1StarterFilePath}\r\n" +
                                                $"Please check your setup!");
            }
        }

        public async Task DownloadFile(Tps1BootLoaderFile file, int timeout, CancellationToken token, IProgress<int> progressInPercent)
        {
            int progressTimeout = 2000;

            using var timeoutCts = new CancellationTokenSource(timeout);
            using var noProgressCts = new CancellationTokenSource();
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(token, timeoutCts.Token, noProgressCts.Token);

            try
            {
                var download = _serialProvider.WriteFile(GetPath(file), linkedCts.Token, progressInPercent);
                var progress = _tps1SerialParser.WaitTps1DownloadProgresses(progressTimeout, CancellationToken.None);

                for (int i = 1; i <= 5; i++)
                {
                    Task firstFinished = await Task.WhenAny(download, progress);
                    if (firstFinished == progress)
                    {
                        try
                        {
                            bool progressResult = await progress;
                            Debug.Assert(progressResult == true);
                            Debug.WriteLine($"Download progress detected! {i}");
                            progress = _tps1SerialParser.WaitTps1DownloadProgresses(progressTimeout, CancellationToken.None);
                        }
                        catch (TimeoutException)
                        {
                            noProgressCts.Cancel();
                            progress = _tps1SerialParser.WaitTps1DownloadProgresses(progressTimeout, CancellationToken.None);
                        }
                    }
                    else
                    {
                        Debug.Assert(firstFinished == download);
                        _tps1SerialParser.StopWaitTps1DownloadProgresses();
                        bool progressResult = await progress;
                        Debug.Assert(progressResult == false);
                        break;
                    }
                }
                await download;
            }
            catch (CanceledAwaitException)
            {
                if (token.IsCancellationRequested)
                    throw new OperationCanceledException("Download file cancelled!");
                else if (timeoutCts.IsCancellationRequested)
                    throw new TimeoutException("Download file timeout!");
                else if (noProgressCts.IsCancellationRequested)
                    throw new NoProgressDetectedException("No download progress detected!");
                else
                    throw;
            }
        }

        private string GetPath(Tps1BootLoaderFile file)
        {
            switch (file)
            {
                case Tps1BootLoaderFile.EraseFlash:
                    return _tps1EraseFlashFilePath;
                case Tps1BootLoaderFile.Starter:
                    return _tps1StarterFilePath;
                default:
                    throw new UnreachableCodeException();
            }
        }

        public async Task PerformMotorolaSrecFileDownload(int timeout, CancellationToken cancellationToken)
        {
            await WriteCommandAsync('s', timeout, cancellationToken);
        }

        public async Task StartDownloadedProgram(int timeout, CancellationToken cancellationToken)
        {
            await WriteCommandAsync('g', timeout, cancellationToken);
        }

        /// <summary>
        /// s:   Perform Motorola SREC File download
        /// g:   Start downloaded program
        /// r:   Wait for Bootmode & perform softreset
        /// t:   Perform hex dump of Target image
        /// u:   Perform hex dump of Updater image
        /// h:   Help function to show input options
        /// </summary>
        private async Task WriteCommandAsync(char command, int timeout, CancellationToken token)
        {
            using var timeoutCts = new CancellationTokenSource(timeout);
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(token, timeoutCts.Token);

            try
            {
                await _serialProvider.WriteLine(command.ToString(), linkedCts.Token);
            }
            catch (Exception)
            {
                if (token.IsCancellationRequested)
                    throw new OperationCanceledException("Write command cancelled!");
                else if (timeoutCts.IsCancellationRequested)
                    throw new TimeoutException("Write command timeout!");
                else
                    throw;
            }
        }
    }
}
