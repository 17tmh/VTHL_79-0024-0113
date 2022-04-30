using ProfiConfig.Common.ViewModel;
using ProfiConfig.View.Utils;
using System.ComponentModel;
using System.Windows.Forms;

namespace ProfiConfig.View
{
    public partial class StatusAndTps1View : UserControl
    {
        private readonly IStatusAndTps1ViewModel _viewModel;

        public string StatusText { get => _statusTextBox.Text; }
        public string Tps1UartText { get => _tps1UartTextBox.Text; }

        public StatusAndTps1View(IStatusAndTps1ViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            _viewModel.PropertyChanged += OnPropertyChanged;
        }

        private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(_viewModel.StatusText))
            {
                _statusTextBox.SetTextThreadSafe(_viewModel.StatusText, false);
                _statusTextBox.ScrollToEndThreadSafe(false);
            }
            else if (e.PropertyName == nameof(_viewModel.Tps1UartText))
            {
                _tps1UartTextBox.SetTextThreadSafe(_viewModel.Tps1UartText, false);
                _tps1UartTextBox.ScrollToEndThreadSafe(false);
            }
        }

        public void StatusTextBoxAppendLine(string s) => _statusTextBox.AppendLineThreadSafe(s, false);
        public void StatusTextBoxAppend(string s) => _statusTextBox.AppendThreadSafe(s, false);
        public void StatusTextBoxClear() => _statusTextBox.ClearThreadSafe(false);

        public void Tps1UartTextBoxAppendLine(string s) => _tps1UartTextBox.AppendLineThreadSafe(s, false);
        public void Tps1UartTextBoxAppend(string s) => _tps1UartTextBox.AppendThreadSafe(s, false);
        public void Tps1UartTextBoxClear() => _tps1UartTextBox.ClearThreadSafe(false);
    }
}
