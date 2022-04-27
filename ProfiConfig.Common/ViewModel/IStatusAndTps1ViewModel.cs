using System.ComponentModel;

namespace ProfiConfig.Common.ViewModel
{
    public interface IStatusAndTps1ViewModel
    {
        string StatusText { get; }
        string Tps1UartText { get; }

        event PropertyChangedEventHandler? PropertyChanged;
    }
}