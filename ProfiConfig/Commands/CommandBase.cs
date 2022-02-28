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
        //private string _toolTip;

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

        //public string ToolTip
        //{
        //    get { return _toolTip; }
        //    set
        //    {
        //        if (_toolTip != value)
        //        {
        //            _toolTip = value;
        //            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ToolTip"));
        //        }
        //    }
        //}

        protected CommandBase()
        {
            _isEnabled = false;
        }

        public abstract void Execute(object arg);
    }
}
