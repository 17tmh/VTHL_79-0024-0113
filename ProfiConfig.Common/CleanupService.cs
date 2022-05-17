using ProfiConfig.Common.Events;
using ProfiConfig.Common.UiServices;
using ProfiConfig.Utils.Serial;
using System.Diagnostics;

namespace ProfiConfig.WinForms.Services
{
    public class CleanupService
    {
        private readonly ISerialConnection _serialProvider;
        private readonly NewModuleService _newModuleService;
        private readonly IMessageBoxDisplayService _messageBoxDisplayService;
        private readonly IApp _app;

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

        public CleanupService(ISerialConnection serialProvider,
                              NewModuleService newModuleService,
                              IMessageBoxDisplayService messageBoxDisplayService,
                              IApp app)
        {
            _serialProvider = serialProvider;
            _newModuleService = newModuleService;
            _messageBoxDisplayService = messageBoxDisplayService;
            _app = app;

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
                //Application.Exit();
                _app.Exit();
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

            if (await _serialProvider.TryCancelRead())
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
