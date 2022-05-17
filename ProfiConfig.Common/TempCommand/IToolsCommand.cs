using System.ComponentModel;

namespace ProfiConfig.Common.TempCommand
{
    public interface IToolsCommand : INotifyPropertyChanged
    {
        bool IsEnabled { get; }

        void Init();
        void Execute(object argument);
    }
}
