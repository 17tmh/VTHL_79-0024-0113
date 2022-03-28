using System;
using System.Runtime.Serialization;

namespace ProfiConfig.Services
{
    [Serializable]
    internal class FsProgExeException : Exception
    {
        public int ExitCode { get; private set; }

        public FsProgExeException()
        {
        }

        public FsProgExeException(int exitCode)
        {
            ExitCode = exitCode;
        }

        public FsProgExeException(int exitCode, string message) : this (message)
        {
            ExitCode = exitCode;
        }

        public FsProgExeException(string message) : base(message)
        {
        }

        public FsProgExeException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected FsProgExeException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}