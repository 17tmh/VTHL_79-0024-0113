using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.Utils
{
    public static class TaskExtensionMethods
    {
        /// <summary>
        /// Source with important explanations:
        /// https://devblogs.microsoft.com/pfxteam/how-do-i-cancel-non-cancelable-async-operations/
        /// 
        /// When reaching "throw new OperationCanceledException" the function is left
        /// and the "task" is never awaited here! If cleaning up is necessary, this must
        /// be done in the calling function.
        /// </summary>
        public static async Task<T> CancelAwait<T>(this Task<T> task, CancellationToken token)
        {
            var tcs = new TaskCompletionSource();
            using var reg = token.Register(s => (s as TaskCompletionSource).TrySetResult(), tcs);
            if (task != await Task.WhenAny(task, tcs.Task))
            {
                throw new CanceledAwaitException("Stopped waiting for task to complete.", token);
            }
            return await task;
        }

        public static async Task CancelAwait(this Task task, CancellationToken token)
        {
            var tcs = new TaskCompletionSource();
            using var reg = token.Register(s => (s as TaskCompletionSource).TrySetResult(), tcs);
            if (task != await Task.WhenAny(task, tcs.Task))
            {
                throw new CanceledAwaitException("Stopped waiting for task to complete.", token);
            }
            await task;
        }
    }
}
