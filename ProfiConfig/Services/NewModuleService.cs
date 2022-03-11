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
                await _tps1BootLoaderService.WaitTps1EnteredBootloader();
                Debug.WriteLine("Yeah");
            }
            catch (Exception)
            {
                throw;
            }

        }

    }
}
