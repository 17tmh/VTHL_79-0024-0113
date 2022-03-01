using System;
using System.Runtime.Serialization;

namespace ProfiConfig.Exceptions
{
    [Serializable]
    public class MacAndSerialExhaustedException : Exception
    {
        public MacAndSerialExhaustedException()
        {
        }

        public MacAndSerialExhaustedException(string message) : base(message)
        {
        }

        public MacAndSerialExhaustedException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected MacAndSerialExhaustedException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}