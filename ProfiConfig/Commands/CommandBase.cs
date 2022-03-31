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
            protected set
            {
                if (_isEnabled != value)
                {
                    _isEnabled = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsEnabled"));
                }
            }
        }

        protected void WireIsEnabledSymmetricWith(IToolsCommand otherCommand)
        {
            otherCommand.PropertyChanged += (_, ea) =>
            {
                if (ea.PropertyName == "IsEnabled")
                {
                    IsEnabled = otherCommand.IsEnabled;
                }
            };
        }

        protected void WireIsEnabledAntisymmetricWith(IToolsCommand otherCommand)
        {
            otherCommand.PropertyChanged += (_, ea) =>
            {
                if (ea.PropertyName == "IsEnabled")
                {
                    IsEnabled = !otherCommand.IsEnabled;
                }
            };
        }

        public void Init()
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsEnabled"));
        }

        public abstract void ExecuteAsync(object argument);
    }
}
