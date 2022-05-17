using ProfiConfig.Common;

namespace ProfiConfig.WinForms.Services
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
