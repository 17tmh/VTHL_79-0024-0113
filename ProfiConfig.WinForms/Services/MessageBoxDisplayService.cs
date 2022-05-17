using ProfiConfig.Common;
using System.Reflection;

namespace ProfiConfig.WinForms.Services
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
