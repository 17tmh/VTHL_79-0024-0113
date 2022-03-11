using System;
using System.Runtime.Serialization;

namespace ProfiConfig.Provider
{
    [Serializable]
    internal class Tps1WaitInterruptedException : Exception
    {
        public Tps1WaitState State { get; private set; }

        public Tps1WaitInterruptedException(string message, Tps1WaitState state) : base(message)
        {
            State = state;
        }

        public Tps1WaitInterruptedException(Tps1WaitState state)
        {
            State = state;
        }

        public Tps1WaitInterruptedException(string message) : base(message)
        {
        }

        public Tps1WaitInterruptedException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected Tps1WaitInterruptedException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}