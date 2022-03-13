using System;
using System.Runtime.Serialization;
using System.Threading;

namespace ProfiConfig.Utils
{
    [Serializable]
    internal class CanceledAwaitException : Exception
    { 
        public CancellationToken Token { get; private set; }

        public CanceledAwaitException()
        {
        }

        public CanceledAwaitException(CancellationToken token)
        {
            Token = token;
        }

        public CanceledAwaitException(string message, CancellationToken token) : base(message)
        {
            Token = token;
        }

        public CanceledAwaitException(string message) : base(message)
        {
        }

        public CanceledAwaitException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected CanceledAwaitException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}