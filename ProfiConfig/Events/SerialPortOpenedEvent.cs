namespace ProfiConfig.Events
{
    public class SerialPortOpenedEvent : IApplicationEvent
    {
        public string Port { get; private set; }

        public SerialPortOpenedEvent(string port)
        {
            Port = port;
        }
    }
}
