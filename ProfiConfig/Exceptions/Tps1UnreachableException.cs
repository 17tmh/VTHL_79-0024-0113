using System;
using System.Runtime.Serialization;

namespace ProfiConfig.Exceptions
{
    [Serializable]
    internal class Tps1UnreachableException : Exception
    {
        public Tps1UnreachableException()
        {
        }

        public Tps1UnreachableException(string message) : base(message)
        {
        }

        public Tps1UnreachableException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected Tps1UnreachableException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}