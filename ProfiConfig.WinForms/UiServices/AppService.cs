using ProfiConfig.Common.UiServices;

namespace ProfiConfig.WinForms.UiServices
{
    internal class AppService : IApp
    {
        public void Exit()
        {
            Application.Exit();
        }

        public void UseWaitCurser(bool value)
        {
            Application.UseWaitCursor = value;
        }
    }
}
