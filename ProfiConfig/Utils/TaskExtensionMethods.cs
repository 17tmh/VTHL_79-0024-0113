using System;
using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.Utils
{
    public static class TaskExtensionMethods
    {
        /// <summary>
        /// Source:
        /// https://devblogs.microsoft.com/pfxteam/how-do-i-cancel-non-cancelable-async-operations/
        /// </summary>
        public static async Task<T> WithCancellation<T>(this Task<T> task, CancellationToken cancellationToken)
        {
            var tcs = new TaskCompletionSource<bool>();
            using (_ = cancellationToken.Register(s => ((TaskCompletionSource<bool>)s).TrySetResult(true), tcs))
            {
                if (task != await Task.WhenAny(task, tcs.Task))
                {
                    throw new OperationCanceledException("OperationCanceledException from extension method: WithCancellation().", cancellationToken);
                }
            }
            return await task;
        }

        /// <summary>
        /// Source:
        /// https://devblogs.microsoft.com/pfxteam/how-do-i-cancel-non-cancelable-async-operations/
        /// </summary>
        public static async Task WithCancellation(this Task task, CancellationToken cancellationToken)
        {
            var tcs = new TaskCompletionSource<bool>();
            using (_ = cancellationToken.Register(s => ((TaskCompletionSource<bool>)s).TrySetResult(true), tcs))
            {
                if (task != await Task.WhenAny(task, tcs.Task))
                {
                    throw new OperationCanceledException("OperationCanceledException from extension method: WithCancellation().", cancellationToken);
                }
            }
            await task;
        }
    }
}
