using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Utils
{
    public static class MiscExtensionMethods
    {
        public static T[] SubArray<T>(this T[] sourceArray, int offset, int length)
        {
            T[] destinationArray = new T[length];
            Array.Copy(sourceArray, offset, destinationArray, 0, length);
            return destinationArray;
        }

        public static string ToFourDigitHex(this UInt16 value)
        {
            return value.ToString("X4");
        }

        public static string ToHex(this byte value)
        {
            return value.ToString("X2");
        }
    }
}
