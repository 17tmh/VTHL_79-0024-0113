using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Commands
{
    public abstract class CommandBase : IToolsCommand
    {
        private bool _isEnabled;
        private bool? _isEnabledStorage;

        public event PropertyChangedEventHandler PropertyChanged; // ...to keep the UI in sync with the properties defined here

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

        protected CommandBase()
        {
            _isEnabled = true; //Must be synchronized with the startup settings in Designer.
            _isEnabledStorage = null;
        }

        public void PushState()
        {
            if(_isEnabledStorage.HasValue)
            {
                throw new Exception("Cannot push state. Pop first!");
            }
            else
            {
                _isEnabledStorage = IsEnabled;
            }
        } 

        public void PopState()
        {
            if (_isEnabledStorage.HasValue)
            {
                IsEnabled = _isEnabledStorage.Value;
            }
            else
            {
                throw new Exception("Cannot pop state. Push first!");
            }
        }

        public abstract void Execute(object argument);

        public void Init()
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsEnabled"));
        }
    }
}
