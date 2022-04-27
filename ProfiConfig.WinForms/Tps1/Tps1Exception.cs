using System;
using System.Runtime.Serialization;

namespace ProfiConfig.Tps1
{
    [Serializable]
    internal class Tps1Exception : ApplicationException
    {
        public Tps1Exception()
        {
        }

        public Tps1Exception(string message) : base(message)
        {
        }

        public Tps1Exception(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected Tps1Exception(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}