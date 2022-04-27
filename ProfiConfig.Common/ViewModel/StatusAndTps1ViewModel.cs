using System.Text;

namespace ProfiConfig.Common.ViewModel
{
    public class StatusAndTps1ViewModel : ViewModelBase, IStatusAndTps1ViewModel
    {
        private StringBuilder _statusText = new(string.Empty);
        private StringBuilder _tps1UartText = new(string.Empty);

        public string StatusText { get => _statusText.ToString(); }
        public string Tps1UartText { get => _tps1UartText.ToString(); }

        public void StatusTextAppend(string s)
        {
            if (!string.IsNullOrEmpty(s))
            {
                _statusText.Append(s);
                RaisePropertyChanged(nameof(StatusText));
            }
        }
        public void StatusTextAppendLine(string s)
        {
            if (!string.IsNullOrEmpty(s))
            {
                _statusText.AppendLine(s);
                RaisePropertyChanged(nameof(StatusText));
            }
        }
        public void Tps1UartTextAppend(string s)
        {
            if (!string.IsNullOrEmpty(s))
            {
                _tps1UartText.Append(s);
                RaisePropertyChanged(nameof(Tps1UartText));
            }
        }
        public void Tps1UartTextAppendLine(string s)
        {
            if (!string.IsNullOrEmpty(s))
            {
                _tps1UartText.AppendLine(s);
                RaisePropertyChanged(nameof(Tps1UartText));
            }
        }

    }
}
