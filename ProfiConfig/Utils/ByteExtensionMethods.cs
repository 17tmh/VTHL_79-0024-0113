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
