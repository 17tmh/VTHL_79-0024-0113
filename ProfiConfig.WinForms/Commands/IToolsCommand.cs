using System.ComponentModel;

namespace ProfiConfig.WinForms.Commands
{
    public interface IToolsCommand : INotifyPropertyChanged
    {
        bool IsEnabled { get; }

        void Init();
        void Execute(object argument);
    }
}
