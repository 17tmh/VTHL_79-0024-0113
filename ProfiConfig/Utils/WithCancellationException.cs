using System;
using System.Runtime.Serialization;
using System.Threading;

namespace ProfiConfig.Utils
{
    [Serializable]
    internal class WithCancellationException : OperationCanceledException
    {
        public WithCancellationException(string message) : base(message)
        {
        }

        public WithCancellationException(string message, CancellationToken token) : base(message, token)
        {
        }
    }
}