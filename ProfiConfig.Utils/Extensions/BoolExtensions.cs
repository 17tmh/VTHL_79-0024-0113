namespace ProfiConfig.Utils.Extensions
{
    public static class BoolExtensions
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
