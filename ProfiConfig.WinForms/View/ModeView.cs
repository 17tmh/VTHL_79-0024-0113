using ProfiConfig.Common.UiServices;

namespace ProfiConfig.WinForms.View
{
    public partial class ModeView : Form
    {
        private NewModuleMode _mode;

        public ModeView()
        {
            InitializeComponent();

            _eraseFlashButton.Click += OnEraseFlashButtonClick;
            _fullInitButton.Click += OnFullInitButtonClick;
        }

        public NewModuleMode GetMode()
        {
            ShowDialog();
            return _mode;
        }

        private void OnEraseFlashButtonClick(object sender, EventArgs e)
        {
            _mode = NewModuleMode.EraseFlash;
            DialogResult = DialogResult.OK;
        }

        private void OnFullInitButtonClick(object sender, EventArgs e)
        {
            _mode = NewModuleMode.FullInit;
            DialogResult = DialogResult.OK;
        }


    }
}
