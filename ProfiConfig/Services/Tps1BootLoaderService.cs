using ProfiConfig.Properties;
using ProfiConfig.Provider;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.Services
{
    public class Tps1BootLoaderService : ITps1BootLoaderService
    {
        enum DownloadFile
        {
            EraseFlash,
            Starter,
        }

        private ISerialProvider _serialProvider;
        private ITps1UartParser _tps1UartParser;

        private string _tps1EraseFlashFilePath;
        private string _tps1StarterFilePath;

        public Tps1BootLoaderService(ISerialProvider serialProvider, ITps1UartParser tps1UartParser)
        {
            _serialProvider = serialProvider;
            _tps1UartParser = tps1UartParser;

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

        //public async Task InitiateDownload(int timeout, CancellationToken globalStateMachineToken)
        //{
        //    try
        //    {

        //        var maintask = _serialProvider.PerformMotorolaSrecFileDownloadAsync(globalStateMachineToken);
        //        var timeoutTask 
        //    }
        //    catch (System.Exception)
        //    {

        //        throw;
        //    }


        //}


        //private async Task DownloadAndStartFileAsync(DownloadFile file)
        //{
        //    try
        //    {
        //        string path;
        //        switch (file)
        //        {
        //            case DownloadFile.EraseFlash:
        //                path = _tpsEraseFlash;
        //                break;
        //            case DownloadFile.Starter:
        //                path = _tpsStarter;
        //                break;
        //            default:
        //                throw new InvalidOperationException("Invalid function argument.");
        //        }

        //        _ctsDownload = new CancellationTokenSource();
        //        _mainView.StatusTextBoxAppendLine($"Starting download ...");
        //        await _serialProvider.PerformMotorolaSrecFileDownload(_ctsDownload.Token);
        //        await Task.Delay(500);
        //        await _serialProvider.DownloadFileAsync(path, _ctsDownload.Token,
        //            new Progress<int>(percent => _mainView.StatusTextBoxAppendLine($"Download progress: {percent}%")));
        //        await Task.Delay(500);
        //        await _serialProvider.StartDownloadedProgram(_ctsDownload.Token);
        //        await _sm.Fire(Event.DownloadFinished);
        //    }
        //    catch (OperationCanceledException)
        //    {
        //        _mainView.StatusTextBoxAppendLine("Download was canceld.");
        //    }
        //    catch (Exception ex)
        //    {
        //        _mainView.StatusTextBoxAppendLine($"Download error:");
        //        _mainView.StatusTextBoxAppendLine(ex.Message);
        //        await _sm.Fire(Event.Terminate);
        //    }
        //    finally
        //    {
        //        _ctsDownload.Dispose();
        //        _ctsDownload = null;
        //    }
        //}
    }
}
