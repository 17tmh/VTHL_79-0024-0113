namespace ProfiConfig.Common.Events
{
    public class LogErrorEvent : IApplicationEvent
    {
        public string Message { get; private set; } = null;

        public LogErrorEvent() { }

        public LogErrorEvent(string message)
        {
            Message = message;
        }
    }
}
