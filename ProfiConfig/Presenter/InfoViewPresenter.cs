using ProfiConfig.Events;
using ProfiConfig.Properties;
using ProfiConfig.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ProfiConfig.Presenter
{
    public class InfoViewPresenter
    {
        IInfoView _infoView;

        public InfoViewPresenter(IInfoView infoView)
        {
            _infoView = infoView;

            _infoView.Product = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyProductAttribute>().Product;
            _infoView.Version = $"Version {Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion}";
            _infoView.HlelNumber = $"HL_EL: {Resources.HlelNumber}";
            _infoView.SupportEmail = $"Contact: {Resources.SupportEmail}";
            _infoView.Company = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyCompanyAttribute>().Company;
            _infoView.Copyright = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyCopyrightAttribute>().Copyright;

            EventAggregator.Instance.Subscribe<InfoViewRequestedMessage>(OnInfoViewRequested);
        }

        private void OnInfoViewRequested(InfoViewRequestedMessage _)
        {
            _infoView.Show();
        }

    }
}
