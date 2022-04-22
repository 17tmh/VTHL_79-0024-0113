namespace ProfiConfig.Utils
{
    public static class MiscUtils
    {
        public static string GetThreadId() => $"ThreadId = {System.Environment.CurrentManagedThreadId}";
    }
}
