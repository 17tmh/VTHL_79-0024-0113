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
        object Arg { get; set; }

        void PushState();
        void PopState();

        void Execute();

    }
}
