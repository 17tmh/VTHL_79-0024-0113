using ProfiConfig.Common.Exceptions;
using ProfiConfig.Common.Handlers;
using ProfiConfig.Events;
using ProfiConfig.Model;
using ProfiConfig.Properties;
using ProfiConfig.Services;
using ProfiConfig.View;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProfiConfig.Presenter
{
    public class MainViewPresenter
    {
        private readonly IMainView _mainView;
        private readonly IMessageBoxDisplayService _messageBoxDisplayService;
        private readonly ISessionService _sessionService;
        private readonly ITps1BootLoaderService _tps1BootLoaderService;
        private readonly ITps1ConfigService _tps1ConfigService;
        private readonly ITps1UpdaterService _tps1UpdaterService;
        private readonly IReportingService _reportingService;
        private readonly ICleanupService _cleanupService;

        private bool _isHelping;

        public MainViewPresenter(IMainView mainView,
                                 IMessageBoxDisplayService messageBoxDisplayService,
                                 ISessionService sessionService,
                                 ITps1BootLoaderService tps1BootLoaderService,
                                 ITps1ConfigService tps1ConfigService,
                                 ITps1UpdaterService tps1UpdaterService,
                                 IReportingService reportingService,
                                 ICleanupService cleanupService)
        {
            _mainView = mainView;
            _messageBoxDisplayService = messageBoxDisplayService;
            _sessionService = sessionService;
            _tps1BootLoaderService = tps1BootLoaderService;
            _tps1ConfigService = tps1ConfigService;
            _tps1UpdaterService = tps1UpdaterService;
            _reportingService = reportingService;
            _cleanupService = cleanupService;

            _isHelping = false;

            _mainView.Shown += MainViewOnShown;
            _mainView.FormClosing += MainViewOnFormClosingAsync;
            _mainView.HelpRequested += MainViewOnHelpRequested;
        }

        private async void MainViewOnFormClosingAsync(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.ApplicationExitCall)
            {
                _messageBoxDisplayService.ShowInformation("ProfiConfig will be closed.\r\n\r\n" +
                                                          "Goodbye!");
            }
            else
            {
                e.Cancel = true;
                await _cleanupService.Exit();
                await Task.Delay(100); // Short break to make logging possible.
                Application.Exit();
            }
        }

        private void MainViewOnHelpRequested(object sender, HelpEventArgs helpevent)
        {
            if (_isHelping == false)
            {
                _isHelping = true;
                _messageBoxDisplayService.ShowInformation($"Click the info button to get help.");
                _isHelping = false;
            }
            helpevent.Handled = true;
        }

        private void MainViewOnShown(object sender, EventArgs e)
        {
            try
            {
                _mainView.Enabled = false;

                // TODO: Make sure that NextFreeMacAddress and NextFreeSerialNumber are within their Min-Max range.
                // TODO: Make sure that TimestampLastModified is later (or equal) than TimestampCreated.

                ProfiConfigSettingsHandler.LoadCurrentSettings(Resources.ProfiConfigSettingsFile);
                ProfiConfigSettingsHandler.ValidateManufacturer();
                ProfiConfigSettingsHandler.ValidateMacSerialRatio();
#if RELEASE
                ProfiConfigSettings.CurrentSettings.ValidateFsprogExePath();
#endif
                EvaluateSerialLeft(ProfiConfigSettingsHandler.CurrentSettings.GetSerialLeft());
                GetSessionInformation();
                SetUpOrderReport();
                InitTps1Services();
                EventAggregator.Instance.Publish(new InitializationCompletedEvent());
                _mainView.Enabled = true;
            }
            catch (Exception ex)
            {
                EventAggregator.Instance.Publish(new LogErrorEvent());
                _messageBoxDisplayService.ShowError(ex.Message);
                Application.Exit();
            }
        }

        private void InitTps1Services()
        {
            _tps1BootLoaderService.ValidateFiles();
            _tps1ConfigService.ProcessSelectedDevice();
            _tps1ConfigService.ValidateFiles();
            _tps1UpdaterService.ConsumeSelectedDevice();
            _tps1UpdaterService.ValidateFiles();
        }

        private void GetSessionInformation()
        {
            switch (_sessionService.GetSessionInformation())
            {
                case SessionDialogResult.Valid:
                    _reportingService.SetCurrentOrderId(_sessionService.OrderId);
                    ProfinetDeviceInfo.SetCurrentDevice(_sessionService.Device);
                    break;
                case SessionDialogResult.Invalid:
                    throw new Exception("Invalid session information!");
                case SessionDialogResult.Quit:
                    Application.Exit();
                    throw new UnreachableCodeException();
                default:
                    throw new UnreachableCodeException();
            }
        }

        private void SetUpOrderReport()
        {
            _reportingService.LoadCurrentOrderReport();
            if (_reportingService.IsNewReport)
            {
                _messageBoxDisplayService.ShowInformation($"Created new order report:\r\n\r\n" +
                                                          $"{_reportingService.CurrentOrderReportFilePath}");
            }
            else
            {
                _messageBoxDisplayService.ShowInformation(
                    $"Found an existing order report to continue with:\r\n\r\n" +
                    $"{_reportingService.CurrentOrderReportFilePath}\r\n\r\n" +
                    $"Created (local time):\r\n{_reportingService.CurrentOrderReport.TimestampCreated.ToLocalTime():yyyy-MM-dd HH:mm:ss}\r\n" +
                    $"Last modified (local time):\r\n{_reportingService.CurrentOrderReport.TimestampLastModified.ToLocalTime():yyyy-MM-dd HH:mm:ss}"
                    );
            }
        }

        private void EvaluateSerialLeft(Int64 serialLeft)
        {
            if (serialLeft == 0)
            {
                throw new Exception("There are no more free MacAddresses and SerialNumbers left!\r\n" +
                                    "Please contact VTHL to get new ones.");
            }
            else if (serialLeft <= Int64.Parse(Properties.Resources.FreeSerialNumbersWarningThreshold))
            {
                _messageBoxDisplayService.ShowInformation($"MacAddresses and SerialNumbers left for only {serialLeft} module(s).\r\n" +
                                                          $"Please contact VTHL to get more.");
            }
        }
    }
}
