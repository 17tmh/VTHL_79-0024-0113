namespace ProfiConfig.Utils.ExtensionMethods
{
    public static class UInt16ExtensionMethods
    {
        public static string ToFourDigitHex(this ushort value) => value.ToString("X4");
    }
}
