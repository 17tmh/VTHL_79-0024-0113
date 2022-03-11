using System;
using System.Diagnostics;
using System.Threading.Tasks;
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

        Tps1BootLoaderService _tps1BootLoaderService;

        public NewModuleService(Tps1BootLoaderService tps1BootLoaderService)
        {
            _tps1BootLoaderService = tps1BootLoaderService;
        }

        public async Task Start()
        {
            try
            {
                Mode mode = new ModeView().GetMode();
                await Launch();
                Debug.WriteLine("Yeah");
            }
            catch (Exception)
            {
                throw;
            }

        }

        private async Task Launch()
        {
            var dialog = new ForceStartView();
            var forceStart = dialog.MyShow();
            var automatic = _tps1BootLoaderService.WaitTps1EnteredBootloader();

            var firstFinished = await Task.WhenAny(forceStart, automatic);
            if(firstFinished == automatic)
            {
                dialog.MyClose();
            }
        }

    }
}
