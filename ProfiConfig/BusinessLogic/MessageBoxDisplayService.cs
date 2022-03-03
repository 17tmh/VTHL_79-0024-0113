using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProfiConfig.BusinessLogic
{
    public class MessageBoxDisplayService : IMessageBoxDisplayService
    {
        string _appName;

        public MessageBoxDisplayService()
        {
            _appName = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyProductAttribute>().Product;
        }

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
