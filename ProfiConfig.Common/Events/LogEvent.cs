using ProfiConfig.Utils.Events;

namespace ProfiConfig.Common.Events
{
    public abstract class LogEvent : IApplicationEvent
    {
        public string Message { get; }

        public LogEvent(string message)
        {
            Message = message;
        }
    }
}
