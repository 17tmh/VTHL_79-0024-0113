namespace ProfiConfig.Common.Utils
{
    public static class MiscUtils
    {
        public static string GetThreadId() => $"ThreadId = {Environment.CurrentManagedThreadId}";
    }
}
