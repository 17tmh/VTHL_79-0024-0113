using System.ComponentModel;

namespace ProfiConfig.Commands
{
    public abstract class CommandBase : IToolsCommand
    {
        private bool _isEnabled;

        public event PropertyChangedEventHandler PropertyChanged;

        public bool IsEnabled
        {
            get { return _isEnabled; }
            set
            {
                if (_isEnabled != value)
                {
                    _isEnabled = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsEnabled"));
                }
            }
        }

        public void Init()
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsEnabled"));
        }

        public abstract void Execute(object argument);
    }
}
