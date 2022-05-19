using ProfiConfig.Utils.Events;

namespace ProfiConfig.Common.Events
{
    public class SerialOpenedEvent : IApplicationEvent
    {
        public string Port { get; private set; }

        public SerialOpenedEvent(string port)
        {
            Port = port;
        }
    }
}
