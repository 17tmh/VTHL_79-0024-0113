using ProfiConfig.Common.Handlers;
using ProfiConfig.Common.Model;
using System.Windows.Forms;

namespace ProfiConfig.View
{
    public partial class SessionView : Form
    {
        public string OrderId { get { return _orderIdTextBox.Text; } }
        public object Device { get { return _profinetDeviceComboBox.SelectedItem; } }

        public SessionView()
        {
            InitializeComponent();

            // Handle the HelpRequested event, stop it from bubbling up.
            HelpRequested += (_, hlpevent) => hlpevent.Handled = true;

            _profinetDeviceComboBox.DropDown += (_, _) => FillWithAvailableDevices();
            _continueButton.Click += (_, _) => DialogResult = DialogResult.OK;
            _quitButton.Click += (_, _) => DialogResult = DialogResult.Abort;

            FillWithAvailableDevices();
            _profinetDeviceComboBox.SelectedIndex = 0;
#if DEBUG
            _orderIdTextBox.Text = "123456789";
#endif
        }

        private void FillWithAvailableDevices()
        {
            _profinetDeviceComboBox.Items.Clear();
            _profinetDeviceComboBox.Items.AddRange(ProfinetDeviceHandler.GetAllDevices());
        }
    }
}
