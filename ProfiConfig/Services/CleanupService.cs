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

        private bool _errorState;
        public event EventHandler ErrorStateChanged;

        public bool ErrorState
        {
            get { return _errorState; }
            protected set
            {
                if (_errorState != value)
                {
                    _errorState = value;
                    ErrorStateChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public CleanupService(ISerialProvider serialProvider, INewModuleService newModuleService)
        {
            _serialProvider = serialProvider;
            _newModuleService = newModuleService;
        }

        public void SetError() => ErrorState = true;


    }
}
