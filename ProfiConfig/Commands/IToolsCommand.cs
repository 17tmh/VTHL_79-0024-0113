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
        void Execute();
        bool IsEnabled { get; set; }
        string ToolTip { get; set; }
    }
}
