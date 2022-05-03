using System.Reflection;

namespace ProfiConfig.WinForms.View
{
    public partial class InfoView : Form
    {
        public InfoView()
        {
            InitializeComponent();

            _copyButton.Click += (_, _) => Clipboard.SetText(_infoTextBox.Text);
            _closeButton.Click += (_, _) => DialogResult = DialogResult.OK;

            string ProductName = Common.Properties.Resources.ProductName;
            string HlelNumber = Common.Properties.Resources.ProductHlelNumber;
            string SupportInfo = Common.Properties.Resources.ProductSupportInfo;

            Assembly UiAssembly = typeof(WinForms.AssemblyRef).Assembly;
            string UiName = UiAssembly.GetName().Name;
            string UiInformationalVersion = UiAssembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion;
            string UiAuthors = UiAssembly.GetCustomAttribute<AssemblyCompanyAttribute>().Company;
            string UiCopyright = UiAssembly.GetCustomAttribute<AssemblyCopyrightAttribute>().Copyright;

            Assembly CommonAssembly = typeof(Common.AssemblyRef).Assembly;
            string CommonName = CommonAssembly.GetName().Name;
            string CommonInformationalVersion = CommonAssembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion;
            string CommonAuthors = CommonAssembly.GetCustomAttribute<AssemblyCompanyAttribute>().Company;
            string CommonCopyright = CommonAssembly.GetCustomAttribute<AssemblyCopyrightAttribute>().Copyright;

            _infoTextBox.Text = $"Product Name: {ProductName}\r\n" +
                                $"Product HL-EL-Number: {HlelNumber}\r\n" +
                                $"Contact {SupportInfo} for support.\r\n" +
                                $"\r\n" +
                                $"User Interface:\r\n" +
                                $"===============\r\n" +
                                $"{UiName}\r\n" +
                                $"{UiInformationalVersion}\r\n" +
                                $"{UiAuthors}\r\n" +
                                $"{UiCopyright}\r\n" +
                                $"\r\n" +
                                $"Library:\r\n" +
                                $"===============\r\n" +
                                $"{CommonName}\r\n" +
                                $"{CommonInformationalVersion}\r\n" +
                                $"{CommonAuthors}\r\n" +
                                $"{CommonCopyright}";

            // Handle the HelpRequested event, stop it from bubbling up.
            HelpRequested += (_, hlpevent) => hlpevent.Handled = true;
        }
    }
}
