using System.Text;

namespace ProfiConfig.Common.ViewModel
{
    public abstract class LoggerViewModelBase : ViewModelBase
    {

        private readonly StringBuilder _text = new(string.Empty);

        public string Text { get { return _text.ToString(); } }

        // Helper property for WinForm
        public string LastAppendedText { get; private set; } = string.Empty;

        public string Header { get; }

        public LoggerViewModelBase(string header)
        {
            Header = header;
        }

        protected void TextAppendLine(string s)
        {
            if (!string.IsNullOrEmpty(s))
            {
                _text.AppendLine(s);
                LastAppendedText = s + "\r\n";
                RaisePropertyChanged(nameof(Text));
                RaisePropertyChanged(nameof(LastAppendedText));
            }
        }

        protected void TextAppend(string s)
        {
            if (!string.IsNullOrEmpty(s))
            {
                _text.Append(s);
                LastAppendedText = s;
                RaisePropertyChanged(nameof(Text));
                RaisePropertyChanged(nameof(LastAppendedText));
            }
        }
    }
}
