using ProfiConfig.Common.ViewModel;
using ProfiConfig.WinForms.UiUtils;

namespace ProfiConfig.WinForms.View
{
    public partial class LoggerView : UserControl
    {
        public LoggerView()
        {
            InitializeComponent();
        }

        internal void HookUp(LoggerViewModelBase loggerViewModel)
        {
            _header.Text = loggerViewModel.Header;
            _text.Text = loggerViewModel.Text;

            loggerViewModel.PropertyChanged += (_, ea) =>
            {
                if (ea.PropertyName == nameof(loggerViewModel.LastAppendedText))
                {
                    _text.AppendThreadSafe(loggerViewModel.LastAppendedText, false);
                }
            };
        }
    }
}
