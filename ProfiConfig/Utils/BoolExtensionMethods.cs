namespace ProfiConfig.Utils
{
    public static class BoolExtensionMethods
    {
        public static int ToInt(this bool value)
        {
            if (value == true)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }
    }
}
