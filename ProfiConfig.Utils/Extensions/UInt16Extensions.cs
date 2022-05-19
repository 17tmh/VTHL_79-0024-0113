namespace ProfiConfig.Utils.Extensions
{
    public static class UInt16Extensions
    {
        public static string ToFourDigitHex(this ushort value) => value.ToString("X4");
    }
}
