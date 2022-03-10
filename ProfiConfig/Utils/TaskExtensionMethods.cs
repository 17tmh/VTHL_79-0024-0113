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
        /// task might be able to throw an OperationCanceledException as well!
        /// Use OperationCanceledException.CancellationToken to check what happened here!
        /// 
        /// After
        /// throw new OperationCanceledException
        /// awaiting the task stops and no exception from there will be caught!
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
