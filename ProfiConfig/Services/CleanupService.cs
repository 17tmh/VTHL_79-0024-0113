using ProfiConfig.Events;
using ProfiConfig.Provider;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProfiConfig.Services
{
    public class CleanupService : ICleanupService
    {
        private readonly ISerialProvider _serialProvider;
        private readonly INewModuleService _newModuleService;
        private readonly IMessageBoxDisplayService _messageBoxDisplayService;

        private bool _errorDetected;
        public event EventHandler ErrorStateChanged;

        public bool ErrorDetected
        {
            get { return _errorDetected; }
            protected set
            {
                if (_errorDetected != value)
                {
                    _errorDetected = value;
                    ErrorStateChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public CleanupService(ISerialProvider serialProvider,
                              INewModuleService newModuleService,
                              IMessageBoxDisplayService messageBoxDisplayService)
        {
            _serialProvider = serialProvider;
            _newModuleService = newModuleService;
            _messageBoxDisplayService = messageBoxDisplayService;

            EventAggregator.Instance.Subscribe<LogErrorEvent>(_ => ErrorDetected = true);
        }

        public async Task Reset()
        {
            try
            {
                await Cleanup();
            }
            catch (TimeoutException ex)
            {
                _messageBoxDisplayService.ShowError(ex.Message);
                Application.Exit();
            }
        }

        public async Task Exit()
        {
            try
            {
                await Cleanup();
            }
            catch (TimeoutException)
            {
                Debug.WriteLine("Swallow exception, as the application is closing anyway.");
            }
        }

        private async Task Cleanup()
        {
            if (!ErrorDetected)
            {
                await _serialProvider.TryCancelOpen();
                await _newModuleService.TryCancelRun();
            }

            if (await _serialProvider.TryCancelReading())
            {
                EventAggregator.Instance.Publish(new LogInfoEvent("Reading stopped..."));
            }

            if (await _serialProvider.TryClose(500))
            {
                EventAggregator.Instance.Publish(new SerialClosedEvent());
            }

            ErrorDetected = false;
        }
    }
}
