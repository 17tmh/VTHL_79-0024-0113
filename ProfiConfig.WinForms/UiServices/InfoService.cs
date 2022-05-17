using ProfiConfig.Common.UiServices;
using ProfiConfig.WinForms.View;

namespace ProfiConfig.WinForms.UiServices
{
    public class InfoService : IInfoService
    {
        public void ShowInfo()
        {
            new InfoView().ShowDialog();
        }
    }
}
