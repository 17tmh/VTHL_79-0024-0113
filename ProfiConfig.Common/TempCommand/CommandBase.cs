using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ProfiConfig.Common.TempCommand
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
                    RaisePropertyChanged();
                }
            }
        }

        private void RaisePropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected void WireIsEnabledSymmetricWith(IToolsCommand otherCommand)
        {
            otherCommand.PropertyChanged += (_, ea) =>
            {
                if (ea.PropertyName == nameof(IsEnabled))
                {
                    IsEnabled = otherCommand.IsEnabled;
                }
            };
        }

        protected void WireIsEnabledAntisymmetricWith(IToolsCommand otherCommand)
        {
            otherCommand.PropertyChanged += (_, ea) =>
            {
                if (ea.PropertyName == nameof(IsEnabled))
                {
                    IsEnabled = !otherCommand.IsEnabled;
                }
            };
        }

        public void Init()
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsEnabled)));
        }

        public abstract void Execute(object argument);
    }
}
