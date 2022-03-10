using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Services
{
    public class NewModuleService
    {
        Tps1BootLoaderService _tps1BootLoaderService;

        public NewModuleService(Tps1BootLoaderService tps1BootLoaderService)
        {
            _tps1BootLoaderService = tps1BootLoaderService;
        }

        public async void Start()
        {
            try
            {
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
