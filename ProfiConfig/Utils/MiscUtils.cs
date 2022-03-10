using System;
using System.Threading;

namespace ProfiConfig.Utils
{
    public static class MiscUtils
    {
        public static string GetThreadId()
        {
            return $"ThreadId = {Thread.CurrentThread.ManagedThreadId}";
        }
    }
}
