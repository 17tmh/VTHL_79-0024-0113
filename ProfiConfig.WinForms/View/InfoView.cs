using System.Reflection;

namespace ProfiConfig.View
{
    public partial class InfoView : Form
    {
        //{
        //    Product = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyProductAttribute>().Product,
        //    Version = $"Version {Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion}",
        //    HlelNumber = $"HL_EL: {Resources.HlelNumber}",
        //    SupportEmail = $"Contact: {Resources.SupportEmail}",
        //    Company = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyCompanyAttribute>().Company,
        //    Copyright = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyCopyrightAttribute>().Copyright
        //};

        public InfoView()
        {
            InitializeComponent();

            _copyButton.Click += (_, _) => Clipboard.SetText(_infoTextBox.Text);
            _closeButton.Click += (_, _) => DialogResult = DialogResult.OK;

            Assembly UiAssembly = typeof(ProfiConfig.WinForms.AssemblyRef).Assembly;
            string UiName = UiAssembly.GetName().Name;
            string UiInformationalVersion = UiAssembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion;
            string UiAuthors = UiAssembly.GetCustomAttribute<AssemblyCompanyAttribute>().Company;
            string UiCopyright = UiAssembly.GetCustomAttribute<AssemblyCopyrightAttribute>().Copyright;

            Assembly CommonAssembly = typeof(ProfiConfig.Common.AssemblyRef).Assembly;
            string CommonName = CommonAssembly.GetName().Name;
            string CommonInformationalVersion = CommonAssembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion;
            string CommonAuthors = CommonAssembly.GetCustomAttribute<AssemblyCompanyAttribute>().Company;
            string CommonCopyright = CommonAssembly.GetCustomAttribute<AssemblyCopyrightAttribute>().Copyright;

            string ProductName = "ProfiConfig";
            string HlelNumber = "12334";

            _infoTextBox.Text = $"{ProductName} / {HlelNumber}\r\n" +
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
