using System;

namespace ProfiConfig.Utils
{
    public static class UInt16ExtensionMethods
    {
        public static string ToFourDigitHex(this UInt16 value)
        {
            return value.ToString("X4");
        }
    }
}
