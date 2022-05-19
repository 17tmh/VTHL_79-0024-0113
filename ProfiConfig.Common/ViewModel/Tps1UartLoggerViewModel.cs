using ProfiConfig.Common.Events;
using ProfiConfig.Utils.Events;

namespace ProfiConfig.Common.ViewModel
{
    public class Tps1UartLoggerViewModel : LoggerViewModelBase
    {
        public Tps1UartLoggerViewModel() : base("TPS1 UART Log")
        {
            SetUpTps1UartLog();
        }

        private void SetUpTps1UartLog()
        {
            EventAggregator.Instance.Subscribe<SerialDataReceivedEvent>(
                ea => TextAppend(ea.Data.Replace("\n\r", "\r\n")));
        }

    }
}
