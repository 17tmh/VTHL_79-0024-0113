using System.Text;

namespace ProfiConfig.Common.ViewModel
{
    public abstract class LoggerViewModelBase : ViewModelBase
    {

        private readonly StringBuilder _text = new(string.Empty);

        public string Text { get { return _text.ToString(); } }

        // Helper property for WinForm
        public string LatelyAppended { get; private set; } = string.Empty;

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
                LatelyAppended = s + "\r\n";
                RaisePropertyChanged(nameof(Text));
            }
        }

        protected void TextAppend(string s)
        {
            if (!string.IsNullOrEmpty(s))
            {
                _text.Append(s);
                LatelyAppended = s;
                RaisePropertyChanged(nameof(Text));
            }
        }
    }
}
