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
        private bool _isHelping;

        public MainViewPresenter(IMainView mainView, IMessageBoxDisplayService messageBoxDisplayService)
        {
            _messageBoxDisplayService = messageBoxDisplayService;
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
            _messageBoxDisplayService.ShowInformation("MainViewOnShown");
        }
    }
}
