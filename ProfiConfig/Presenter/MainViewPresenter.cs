using System;
using System.Windows.Forms;
using ProfiConfig.View;
using ProfiConfig.Services;
using ProfiConfig.Model;
using ProfiConfig.Events;

namespace ProfiConfig.Presenter
{
    public class MainViewPresenter
    {
        private readonly IMessageBoxDisplayService _messageBoxDisplayService;
        private readonly IProfiConfigSettingsService _profiConfigSettingsService;
        private readonly ISessionService _sessionService;
        private readonly ITps1BootLoaderService _tps1BootLoaderService;
        private readonly ITps1ConfigService _tps1ConfigService;
        private readonly ITps1UpdaterService _tps1UpdaterService;
        private readonly IReportingService _reportingService;

        private bool _isHelping;

        public MainViewPresenter(IMainView mainView,
                                 IMessageBoxDisplayService messageBoxDisplayService,
                                 IProfiConfigSettingsService profiConfigSettingsService,
                                 ISessionService sessionService,
                                 ITps1BootLoaderService tps1BootLoaderService,
                                 ITps1ConfigService tps1ConfigService,
                                 ITps1UpdaterService tps1UpdaterService,
                                 IReportingService reportingService)
        {
            _messageBoxDisplayService = messageBoxDisplayService;
            _profiConfigSettingsService = profiConfigSettingsService;
            _sessionService = sessionService;
            _tps1BootLoaderService = tps1BootLoaderService;
            _tps1ConfigService = tps1ConfigService;
            _tps1UpdaterService = tps1UpdaterService;
            _reportingService = reportingService;

            _isHelping = false;

            mainView.Shown += MainViewOnShown;
            mainView.FormClosing += MainViewOnFormClosing;
            mainView.HelpRequested += MainViewOnHelpRequested;
        }

        private void MainViewOnFormClosing(object sender, FormClosingEventArgs e)
        {
            _messageBoxDisplayService.ShowInformation("MainViewOnFormClosing");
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
                _profiConfigSettingsService.LoadSettings();
                _profiConfigSettingsService.ValidateSettings();
                EvaluateSerialLeft(_profiConfigSettingsService.GetSerialLeft());

                if (_sessionService.GetSessionInformation())
                {
                    _reportingService.SetOrderId(_sessionService.OrderId);
                    ProfinetDeviceInfo.SetCurrentDevice(_sessionService.Device);
                    EventAggregator.Instance.Publish(new ProfinetDeviceSelectedEvent());
                }
                else
                {
                    throw new Exception("Invalid session information!");
                }

                _tps1BootLoaderService.ValidateFiles();
                _tps1ConfigService.ValidateFiles();
                _tps1UpdaterService.ValidateFiles();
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
                throw new Exception("Number of free MacAddresses and number of free SerialNumbers are both zero!\r\n" +
                                                    "Please contact VTHL.");
            }
            else if(serialLeft <= Int64.Parse(Properties.Resources.FreeSerialNumbersWarningThreshold))
            {
                _messageBoxDisplayService.ShowInformation($"MacAddresses and SerialNumbers left for only {serialLeft} module(s).\r\n" +
                                                          "Please contact VTHL.");
            }
        }
    }
}
