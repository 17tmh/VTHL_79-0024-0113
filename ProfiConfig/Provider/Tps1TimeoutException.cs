using System;
using System.Runtime.Serialization;

namespace ProfiConfig.Provider
{
    [Serializable]
    internal class Tps1TimeoutException : Exception
    {
        public Tps1WaitState State { get; private set; }

        public Tps1TimeoutException(string message, Tps1WaitState state) : base(message)
        {
            State = state;
        }

        public Tps1TimeoutException(Tps1WaitState state)
        {
            State = state;
        }

        public Tps1TimeoutException(string message) : base(message)
        {
        }

        public Tps1TimeoutException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected Tps1TimeoutException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}