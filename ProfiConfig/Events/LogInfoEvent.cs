namespace ProfiConfig.Events
{
    public class LogInfoEvent : IApplicationEvent
    {
        public string InfoText { get; private set; }

        public LogInfoEvent(string infoText)
        {
            InfoText = infoText;
        }
    }
}
