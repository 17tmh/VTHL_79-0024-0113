using System.Text;

namespace ProfiConfig.Common.ViewModel
{
    public abstract class LoggerViewModelBase : ViewModelBase
    {

        private readonly StringBuilder _text = new(string.Empty);

        public string Text { get { return _text.ToString(); } }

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
                RaisePropertyChanged(nameof(Text));
            }
        }

        protected void TextAppend(string s)
        {
            if (!string.IsNullOrEmpty(s))
            {
                _text.Append(s);
                RaisePropertyChanged(nameof(Text));
            }
        }
    }
}
