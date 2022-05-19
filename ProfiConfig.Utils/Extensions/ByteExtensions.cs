namespace ProfiConfig.Utils.Extensions
{
    public static class ByteExtensions
    {
        public static string ToHex(this byte value) => value.ToString("X2");
    }
}
