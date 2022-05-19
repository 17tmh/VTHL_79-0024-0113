using ProfiConfig.Utils.Events;

namespace ProfiConfig.Common.Events
{
    public class SerialDataReceivedEvent : IApplicationEvent
    {
        public string Data { get; private set; }

        public SerialDataReceivedEvent(string data)
        {
            Data = data;
        }
    }
}
