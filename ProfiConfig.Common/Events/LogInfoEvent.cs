namespace ProfiConfig.Common.Events
{
    public class LogInfoEvent : IApplicationEvent
    {
        public string Message { get; private set; }

        public LogInfoEvent(string message)
        {
            Message = message;
        }
    }
}
