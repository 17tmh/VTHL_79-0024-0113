using ProfiConfig.Exceptions;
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
        private ISerialProvider _serialProvider;
        private ITps1SerialParser _tps1SerialParser;

        private string _tps1EraseFlashFilePath;
        private string _tps1StarterFilePath;

        public Tps1BootLoaderService(ISerialProvider serialProvider, ITps1SerialParser tps1SerialParser)
        {
            _serialProvider = serialProvider;
            _tps1SerialParser = tps1SerialParser;

            _tps1EraseFlashFilePath = Resources.ConfigDataDirectoryPath + @"\" + Resources.Tps1EraseFlashFile;
            _tps1StarterFilePath = Resources.ConfigDataDirectoryPath + @"\" + Resources.Tps1StarterFile;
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

        public async Task PerformMotorolaSrecFileDownloadAsync(int timeout, CancellationToken cancellationToken)
        {
            await WriteCommandAsync('s', timeout, cancellationToken);
        }

        public async Task StartDownloadedProgramAsync(int timeout, CancellationToken cancellationToken)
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
            var timeoutCts = new CancellationTokenSource(timeout);
            var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(token, timeoutCts.Token);

            try
            {
                await _serialProvider.WriteCharacter(command, linkedCts.Token);
            }
            catch (Exception ex)
            {
                if (ex is OperationCanceledException && timeoutCts.IsCancellationRequested)
                    throw new TimeoutException();
                else
                    throw;
            }
            finally
            {
                timeoutCts.Dispose();
                linkedCts.Dispose();
            }
        }

        public async Task DownloadFileAsync(Tps1BootLoaderFile file, int timeout, CancellationToken token, IProgress<int> progressInPercent)
        {
            var timeoutCts = new CancellationTokenSource(timeout);
            var noProgressCts = new CancellationTokenSource();
            var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(token, timeoutCts.Token, noProgressCts.Token);

            //Task t1;
            //Task t2;
            //Task all;

            await Task.Delay(1000);

            try
            {
                //t1 = _tps1UartParser.WaitForProgress(2000, token);
                //t2 = _serialProvider.WriteFileAsync(GetPath(file), linkedCts.Token, progressInPercent);
                //all = Task.WhenAll(t1, t2);
                //await all;


                //_tps1UartParser.GetAndResetProgressFlag();
                //_ = CancelIfNoProgressAsync(3, 2000, noProgressCts);
                //await _serialProvider.WriteFileAsync(GetPath(file), linkedCts.Token, progressInPercent);
            }
            catch (Exception ex)
            {
                if (ex is OperationCanceledException && timeoutCts.IsCancellationRequested)
                    throw new TimeoutException();
                else if (ex is OperationCanceledException && noProgressCts.IsCancellationRequested)
                    throw new NoProgressDetectedException();
                else
                    throw;
            }
            finally
            {
                timeoutCts.Dispose();
                noProgressCts.Dispose();
                linkedCts.Dispose();
            }
        }

        //public async Task WaitTps1EnteredBootloader()
        //{
        //    var tcs = new TaskCompletionSource();
        //    EventHandler callback = null;
        //    callback = (_, _) =>
        //    {
        //        _tps1SerialParser.Tps1EnteredBootloader -= callback;
        //        tcs.SetResult();
        //    };
        //    _tps1SerialParser.Tps1EnteredBootloader += callback;
        //    await tcs.Task;
        //}

        //private async Task CancelIfNoProgressAsync(int iterations, int waitTime, CancellationTokenSource cts)
        //{
        //    for (int i = 0; i < iterations; i++)
        //    {
        //        await Task.Delay(waitTime);
        //        if (_tps1UartParser.GetAndResetProgressFlag() == false)
        //        {
        //            try
        //            {
        //                cts.Cancel();
        //            }
        //            catch (ObjectDisposedException)
        //            {
        //                Debug.WriteLine("CancellationTokenSource is already disposed!");
        //                break;
        //            }
        //        }
        //        else
        //        {
        //            Debug.WriteLine("Progress detected!");
        //        }
        //    }
        //    Debug.WriteLine("Progress detection finished!");
        //}

        private string GetPath(Tps1BootLoaderFile file)
        {
            switch (file)
            {
                case Tps1BootLoaderFile.EraseFlash:
                    return _tps1EraseFlashFilePath;
                case Tps1BootLoaderFile.Starter:
                    return _tps1StarterFilePath;
                default:
                    throw new ReachedUnreachableCodeException();
            }
        }
    }
}
