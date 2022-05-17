using ProfiConfig.Common.UiServices;
using ProfiConfig.WinForms.View;
using System.Diagnostics;

namespace ProfiConfig.WinForms.UiServices
{
    public class InfoService : IInfoService
    {
        public void ShowInfo()
        {
            var infoView = new InfoView();

            //var iVersion = typeof(InfoService).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion;

            //infoView.Product = "Product";
            //infoView.Version = $"{iVersion}";
            //infoView.HlelNumber = "HlelNumber";
            //infoView.SupportEmail = "SupportEmail";
            //infoView.Company = "Company";
            //infoView.Copyright = "Copyright";

            //{
            //    Product = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyProductAttribute>().Product,
            //    Version = $"Version {Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion}",
            //    HlelNumber = $"HL_EL: {Resources.HlelNumber}",
            //    SupportEmail = $"Contact: {Resources.SupportEmail}",
            //    Company = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyCompanyAttribute>().Company,
            //    Copyright = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyCopyrightAttribute>().Copyright
            //};

            var result = infoView.ShowDialog();
            Debug.Assert(result == DialogResult.OK);
        }
    }
}
