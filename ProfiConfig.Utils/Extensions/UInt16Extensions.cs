namespace ProfiConfig.Utils.Extensions
{
    public static class UInt16Extensions
    {
        public static string ToFourDigitHex(this UInt16 value) => value.ToString("X4");
    }
}
