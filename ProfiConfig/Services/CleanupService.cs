using ProfiConfig.Provider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Services
{
    public class CleanupService : ICleanupService
    {
        private readonly ISerialProvider _serialProvider;
        private readonly INewModuleService _newModuleService;


        public CleanupService(ISerialProvider serialProvider, INewModuleService newModuleService)
        {
            _serialProvider = serialProvider;
            _newModuleService = newModuleService;
        }


    }
}
