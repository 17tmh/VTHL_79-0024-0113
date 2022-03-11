using System;
using System.Runtime.Serialization;

namespace ProfiConfig.Utils
{
    [Serializable]
    internal class ReachedUnreachableCodeException : Exception
    {
        public ReachedUnreachableCodeException()
        {
        }

        public ReachedUnreachableCodeException(string message) : base(message)
        {
        }

        public ReachedUnreachableCodeException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected ReachedUnreachableCodeException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}