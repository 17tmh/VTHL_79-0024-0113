using ProfiConfig.Properties;
using ProfiConfig.View;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;

namespace ProfiConfig.Services
{
    public class InfoService : IInfoService
    {
        public void ShowInfo()
        {
            var infoView = new InfoView();

            infoView.Product = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyProductAttribute>().Product;
            infoView.Version = $"Version {Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion}";
            infoView.HlelNumber = $"HL_EL: {Resources.HlelNumber}";
            infoView.SupportEmail = $"Contact: {Resources.SupportEmail}";
            infoView.Company = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyCompanyAttribute>().Company;
            infoView.Copyright = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyCopyrightAttribute>().Copyright;

            var result = infoView.ShowDialog();
            Debug.Assert(result == DialogResult.OK);
        }
    }
}
