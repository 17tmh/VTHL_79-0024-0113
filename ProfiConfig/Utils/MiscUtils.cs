using System.Threading;

namespace ProfiConfig.Utils
{
    public static class MiscUtils
    {
        public static string GetThreadId() => $"ThreadId = {Thread.CurrentThread.ManagedThreadId}";
    }
}
