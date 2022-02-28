using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Commands
{
    public interface IToolsCommand : INotifyPropertyChanged
    {
        bool IsEnabled { get; set; }
        //string ToolTip { get; set; }

        void Execute(object arg);
    }
}
