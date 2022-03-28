using System;
using System.Runtime.Serialization;

namespace ProfiConfig.Services
{
    [Serializable]
    internal class NoProgressDetectedException : ApplicationException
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