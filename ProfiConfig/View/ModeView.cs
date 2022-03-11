using System;
using System.Windows.Forms;
using ProfiConfig.Services;

namespace ProfiConfig.View
{
    public partial class ModeView : Form, IModeView
    {
        private NewModuleService.Mode _mode;

        public ModeView()
        {
            InitializeComponent();

            _eraseFlashButton.Click += OnEraseFlashButtonClick;
            _fullInitButton.Click += OnFullInitButtonClick;
        }

        public NewModuleService.Mode GetMode()
        {
            ShowDialog();
            return _mode;
        }

        private void OnEraseFlashButtonClick(object sender, EventArgs e)
        {
            _mode = NewModuleService.Mode.EraseFlash;
            DialogResult = DialogResult.OK;
        }

        private void OnFullInitButtonClick(object sender, EventArgs e)
        {
            _mode = NewModuleService.Mode.FullInit;
            DialogResult = DialogResult.OK;
        }


    }
}
