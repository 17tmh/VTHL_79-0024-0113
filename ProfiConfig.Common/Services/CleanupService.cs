using ProfiConfig.Common.Events;
using ProfiConfig.Common.UiServices;
using ProfiConfig.Utils.Events;
using ProfiConfig.Utils.Serial;
using System.Diagnostics;

namespace ProfiConfig.Common.Services
{
    public class CleanupService
    {
        private readonly ISerialConnection _serialConnection;
        private readonly NewModuleService _newModuleService;
        private readonly IMessageBoxDisplayService _messageBoxDisplayService;
        private readonly IApp _app;

        private bool _errorDetected;
        public event EventHandler? ErrorStateChanged;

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

        public CleanupService(ISerialConnection serialConnection,
                              NewModuleService newModuleService,
                              IMessageBoxDisplayService messageBoxDisplayService,
                              IApp app)
        {
            _serialConnection = serialConnection;
            _newModuleService = newModuleService;
            _messageBoxDisplayService = messageBoxDisplayService;
            _app = app;

            EventAggregator.Instance.Subscribe<ErrorEvent>(_ => ErrorDetected = true);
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
                await _serialConnection.TryCancelOpen();
                await _newModuleService.TryCancelRun();
            }

            if (await _serialConnection.TryCancelRead())
            {
                EventAggregator.Instance.Publish(new StatusEvent("Reading stopped..."));
            }

            if (await _serialConnection.TryClose(500))
            {
                EventAggregator.Instance.Publish(new SerialClosedEvent());
            }

            ErrorDetected = false;
        }
    }
}
