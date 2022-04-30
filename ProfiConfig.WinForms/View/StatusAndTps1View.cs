using ProfiConfig.Common.ViewModel;
using ProfiConfig.View.Utils;
using System.ComponentModel;
using System.Windows.Forms;

namespace ProfiConfig.View
{
    public partial class StatusAndTps1View : UserControl
    {
        private readonly IStatusAndTps1ViewModel _viewModel;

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
    }
}
