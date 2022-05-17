namespace ProfiConfig.Utils.ExtensionMethods
{
    public static class ByteExtensionMethods
    {
        public static string ToHex(this byte value) => value.ToString("X2");
    }
}
