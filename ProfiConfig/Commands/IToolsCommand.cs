using System.ComponentModel;

namespace ProfiConfig.Commands
{
    public interface IToolsCommand : INotifyPropertyChanged
    {
        bool IsEnabled { get; }

        void Init();
        void ExecuteAsync(object argument);
    }
}
