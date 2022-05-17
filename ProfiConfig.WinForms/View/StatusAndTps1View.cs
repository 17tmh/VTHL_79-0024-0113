using ProfiConfig.Common.ViewModel;
using ProfiConfig.WinForms.View.Utils;
using System.ComponentModel;

namespace ProfiConfig.WinForms.View
{
    public partial class StatusAndTps1View : UserControl
    {
        private IStatusAndTps1ViewModel _viewModel;

        public StatusAndTps1View()
        {
            InitializeComponent();
        }

        public void HookUp(IStatusAndTps1ViewModel viewModel)
        {
            _viewModel = viewModel;
            viewModel.PropertyChanged += OnPropertyChanged;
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
    }
}
