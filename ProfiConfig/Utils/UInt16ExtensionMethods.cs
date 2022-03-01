using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
