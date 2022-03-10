using System;
using System.Windows.Forms;
using ProfiConfig.View;
using ProfiConfig.Services;
using ProfiConfig.Model;
using ProfiConfig.Events;
using ProfiConfig.Properties;
using ProfiConfig.Exceptions;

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

        private bool _isHelping;

        public MainViewPresenter(IMainView mainView,
                                 IMessageBoxDisplayService messageBoxDisplayService,
                                 ISessionService sessionService,
                                 ITps1BootLoaderService tps1BootLoaderService,
                                 ITps1ConfigService tps1ConfigService,
                                 ITps1UpdaterService tps1UpdaterService,
                                 IReportingService reportingService)
        {
            _mainView = mainView;
            _messageBoxDisplayService = messageBoxDisplayService;
            _sessionService = sessionService;
            _tps1BootLoaderService = tps1BootLoaderService;
            _tps1ConfigService = tps1ConfigService;
            _tps1UpdaterService = tps1UpdaterService;
            _reportingService = reportingService;

            _isHelping = false;

            _mainView.Shown += MainViewOnShown;
            _mainView.FormClosing += MainViewOnFormClosing;
            _mainView.HelpRequested += MainViewOnHelpRequested;
        }

        private void MainViewOnFormClosing(object sender, FormClosingEventArgs e)
        {
            EventAggregator.Instance.Publish(new ExitEvent());
            _messageBoxDisplayService.ShowInformation("ProfiConfig shutting down.\r\n" +
                                                      "Goodbye");
        }

        private void MainViewOnHelpRequested(object sender, HelpEventArgs hlpevent)
        {
            if (_isHelping == false)
            {
                _isHelping = true;
                _messageBoxDisplayService.ShowInformation($"Click the info button to get help.");
                _isHelping = false;
            }
            hlpevent.Handled = true;
        }


        private void MainViewOnShown(object sender, EventArgs e)
        {
            try
            {
                _mainView.Enabled = false;

                ProfiConfigSettings.LoadCurrentSettings(Resources.ProfiConfigSettingsFilePath);
                ProfiConfigSettings.CurrentSettings.Validate();
                EvaluateSerialLeft(ProfiConfigSettings.CurrentSettings.SerialLeft);

                switch (_sessionService.GetSessionInformation())
                {
                    case SessionService.Result.Valid:
                        _reportingService.SetOrderId(_sessionService.OrderId);
                        ProfinetDeviceInfo.SetCurrentDevice(_sessionService.Device);
                        EventAggregator.Instance.Publish(new ProfinetDeviceSelectedEvent());
                        break;
                    case SessionService.Result.Invalid:
                        throw new Exception("Invalid session information!");
                    case SessionService.Result.Quit:
                        throw new Exception("Quit!");
                    default:
                        throw new ReachedUnreachableCodeException();
                }

                _tps1BootLoaderService.ValidateFiles();
                _tps1ConfigService.ValidateFiles();
                _tps1UpdaterService.ValidateFiles();

                _mainView.Enabled = true;
                EventAggregator.Instance.Publish(new InitializationCompletedEvent());
            }
            catch (Exception ex)
            {
                _messageBoxDisplayService.ShowError(ex.Message);
                Application.Exit();
            }
        }

        private void EvaluateSerialLeft(Int64 serialLeft)
        {
            if(serialLeft == 0)
            {
                throw new Exception("There are no more free MacAddresses and SerialNumbers left!\r\n" +
                                    "Please contact VTHL to new ones.");
            }
            else if(serialLeft <= Int64.Parse(Properties.Resources.FreeSerialNumbersWarningThreshold))
            {
                _messageBoxDisplayService.ShowInformation($"MacAddresses and SerialNumbers left for only {serialLeft} module(s).\r\n" +
                                                          $"Please contact VTHL to get more.");
            }
        }
    }
}
