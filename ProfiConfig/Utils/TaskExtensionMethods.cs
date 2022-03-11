using System;
using System.Runtime.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.Utils
{
    public static class TaskExtensionMethods
    {
        /// <summary>
        /// Source:
        /// https://devblogs.microsoft.com/pfxteam/how-do-i-cancel-non-cancelable-async-operations/
        /// 
        /// On "throw new OperationCanceledException" the function is left and the "task"
        /// is never awaited, hence any exception that might happen there later on
        /// won't be caught!
        /// </summary>
        public static async Task<T> WithCancellation<T>(this Task<T> task, CancellationToken token)
        {
            var tcs = new TaskCompletionSource<bool>();
            using (_ = token.Register(s => ((TaskCompletionSource<bool>)s).TrySetResult(true), tcs))
            {
                if (task != await Task.WhenAny(task, tcs.Task))
                {
                    throw new WithCancellationException("Left non-cancelable operation!", token);
                }
            }
            return await task;
        }

        public static async Task WithCancellation(this Task task, CancellationToken token)
        {
            var tcs = new TaskCompletionSource<bool>();
            using (_ = token.Register(s => ((TaskCompletionSource<bool>)s).TrySetResult(true), tcs))
            {
                if (task != await Task.WhenAny(task, tcs.Task))
                {
                    throw new WithCancellationException("Left non-cancelable operation!", token);
                }
            }
            await task;
        }
    }
}
