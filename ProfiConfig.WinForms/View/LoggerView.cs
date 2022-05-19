using ProfiConfig.Common.ViewModel;
using ProfiConfig.WinForms.UiUtils;
using System.Diagnostics;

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
                switch (ea.PropertyName)
                {
                    case nameof(loggerViewModel.Text):
                        //_text.SetTextThreadSafe(loggerViewModel.Text, false);
                        //_text.ScrollToEndThreadSafe(false);
                        _text.AppendText(loggerViewModel.LatelyAppended);
                        break;
                    default:
                        Debug.Assert(false);
                        break;
                }
            };
        }
    }
}
