namespace ProfiConfig.Utils.ExtensionMethods
{
    public static class BoolExtensionMethods
    {
        public static int ToInt(this bool value) => value ? 1 : 0;

        public static bool IfTrueRun(this bool value, Action action)
        {
            if (value)
                action.Invoke();

            return value;
        }
    }
}
