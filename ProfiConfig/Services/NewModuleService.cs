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
            var tcs = new CancellationTokenSource();

            try
            {
                Mode mode = new ModeView().GetMode();
                await Launch(tcs.Token);
                Debug.WriteLine("Yeah");
            }
            catch (Exception)
            {
                throw;
            }

        }

        private async Task Launch(CancellationToken token)
        {
            var dialog = new ForceStartView();
            var forceStart = dialog.MyShow();
            var automatic = _tps1SerialParser.WaitTps1EnteredBootloader(0, token);

            var firstFinished = await Task.WhenAny(forceStart, automatic);
            if(firstFinished == automatic)
            {
                dialog.MyClose();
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
