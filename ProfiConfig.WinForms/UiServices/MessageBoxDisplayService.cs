using System.Reflection;
using ProfiConfig.Common.UiServices;

namespace ProfiConfig.WinForms.UiServices
{
    public class MessageBoxDisplayService : IMessageBoxDisplayService
    {
        private readonly string _appName = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyProductAttribute>().Product;

        public void ShowInformation(string message)
        {
            MessageBox.Show(message, _appName + " Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void ShowError(string message)
        {
            MessageBox.Show(message, _appName + " Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
