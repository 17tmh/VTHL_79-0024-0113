using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Utils
{
    public static class ByteExtensionMethods
    {
        public static string ToHex(this byte value)
        {
            return value.ToString("X2");
        }
    }
}
