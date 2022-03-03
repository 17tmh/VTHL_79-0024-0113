using ProfiConfig.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProfiConfig.Services;
using System.Windows.Forms;

namespace ProfiConfig.Presenter
{
    public class MainViewPresenter
    {
        private readonly IMessageBoxDisplayService _messageBoxDisplayService;
        private readonly IProfiConfigSettingsService _profiConfigSettingsService;
        private readonly ITps1BootLoaderService _tps1BootLoaderService;
        private readonly ITps1ConfigService _tps1ConfigService;
        private readonly ITps1UpdaterService _tps1UpdaterService;

        private bool _isHelping;

        public MainViewPresenter(IMainView mainView,
                                 IMessageBoxDisplayService messageBoxDisplayService,
                                 IProfiConfigSettingsService profiConfigSettingsService,
                                 ITps1BootLoaderService tps1BootLoaderService,
                                 ITps1ConfigService tps1ConfigService,
                                 ITps1UpdaterService tps1UpdaterService)
        {
            _messageBoxDisplayService = messageBoxDisplayService;
            _profiConfigSettingsService = profiConfigSettingsService;
            _tps1BootLoaderService = tps1BootLoaderService;
            _tps1ConfigService = tps1ConfigService;
            _tps1UpdaterService = tps1UpdaterService;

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
            }
            catch (Exception ex)
            {
                _messageBoxDisplayService.ShowError(ex.Message);
            }
        }

        private void EvaluateSerialLeft(Int64 serialLeft)
        {
            if(serialLeft == 0)
            {
                _messageBoxDisplayService.ShowError("Number of free MacAddresses and number of free SerialNumbers are both zero!\r\n" +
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
