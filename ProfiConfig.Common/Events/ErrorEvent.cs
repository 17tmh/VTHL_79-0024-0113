namespace ProfiConfig.Common.Events
{
    public class ErrorEvent : LogEvent
    {
        public ErrorEvent(string message) : base(message)
        {
        }
    }
}
