using System;
using System.Runtime.Serialization;

namespace ProfiConfig.Exceptions
{
    [Serializable]
    internal class NoProgressDetectedException : Exception
    {
        public NoProgressDetectedException()
        {
        }

        public NoProgressDetectedException(string message) : base(message)
        {
        }

        public NoProgressDetectedException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected NoProgressDetectedException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}