using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using ProfiConfig.Provider;
using ProfiConfig.View;

namespace ProfiConfig.Services
{
    public class NewModuleService
    {
        public enum Mode
        {
            EraseFlash,
            FullInit,
        }

        ITps1SerialParser _tps1SerialParser;
        Tps1BootLoaderService _tps1BootLoaderService;


        public NewModuleService(ITps1SerialParser tps1SerialParser, Tps1BootLoaderService tps1BootLoaderService)
        {
            _tps1SerialParser = tps1SerialParser;
            _tps1BootLoaderService = tps1BootLoaderService;
        }

        public async Task Start()
        {
            //var tcs = new CancellationTokenSource();

            try
            {
                Mode mode = new ModeView().GetMode();
                await Launch(CancellationToken.None);

                Debug.WriteLine("Erase Flash");
                await _tps1BootLoaderService.PerformMotorolaSrecFileDownload(100, CancellationToken.None);
                await Task.Delay(500);
                await _tps1BootLoaderService.DownloadFile(Tps1BootLoaderFile.EraseFlash, 30000, CancellationToken.None, null);
                await Task.Delay(500);
                await _tps1BootLoaderService.StartDownloadedProgram(100, CancellationToken.None);

                Debug.WriteLine("Waiting to renter bootloader.");
                await _tps1SerialParser.WaitTps1EnteredBootloader(15000, CancellationToken.None);

                if (mode == Mode.EraseFlash)
                    return;

                Debug.WriteLine("Starter");
                await _tps1BootLoaderService.PerformMotorolaSrecFileDownload(100, CancellationToken.None);
                await Task.Delay(500);
                await _tps1BootLoaderService.DownloadFile(Tps1BootLoaderFile.Starter, 30000, CancellationToken.None, null);
                await Task.Delay(500);
                await _tps1BootLoaderService.StartDownloadedProgram(100, CancellationToken.None);

                Debug.WriteLine("Waiting for expecting config.");
                await _tps1SerialParser.WaitTps1ExpectsConfiguration(15000, CancellationToken.None);

                Debug.WriteLine("Send config now!");

            }
            catch (Exception)
            {
                throw;
            }

        }

        private async Task Launch(CancellationToken token)
        {
            var launcher = new LauncherView();
            var forceStart = launcher.StartByForce();
            var automatic = _tps1SerialParser.WaitTps1EnteredBootloader(-1, token);

            var firstFinished = await Task.WhenAny(forceStart, automatic);
            if(firstFinished == automatic)
            {
                launcher.Abort();
                bool forceStartResult = await forceStart;
                bool automaticResult = await automatic;
                Debug.Assert(forceStartResult == false);
                Debug.Assert(automaticResult == true);
                
            }
            else
            {
                _tps1SerialParser.StopWaitTps1EnteredBootloader();
                bool forceStartResult = await forceStart;
                bool automaticResult = await automatic;
                Debug.Assert(forceStartResult == true);
                Debug.Assert(automaticResult == false);
            }
        }
    }
}
