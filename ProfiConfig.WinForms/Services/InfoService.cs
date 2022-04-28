using ProfiConfig.View;
using ProfiConfig.WinForms.Properties;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;

namespace ProfiConfig.Services
{
    public class InfoService : IInfoService
    {
        public void ShowInfo()
        {
            var infoView = new InfoView
            {
                Product = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyProductAttribute>().Product,
                Version = $"Version {Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion}",
                HlelNumber = $"HL_EL: {Resources.HlelNumber}",
                SupportEmail = $"Contact: {Resources.SupportEmail}",
                Company = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyCompanyAttribute>().Company,
                Copyright = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyCopyrightAttribute>().Copyright
            };

            var result = infoView.ShowDialog();
            Debug.Assert(result == DialogResult.OK);
        }
    }
}
