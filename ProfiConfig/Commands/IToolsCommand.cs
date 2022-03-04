using System.ComponentModel;

namespace ProfiConfig.Commands
{
    public interface IToolsCommand : INotifyPropertyChanged
    {
        bool IsEnabled { get; set; }

        void Init();
        void Execute(object argument);
    }
}
