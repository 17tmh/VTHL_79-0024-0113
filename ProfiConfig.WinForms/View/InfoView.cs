using ProfiConfig.Common;
using System.Diagnostics;
using System.Reflection;
using System.Text;

namespace ProfiConfig.View
{
    public partial class InfoView : Form
    { 

        //public string Product { set { _label1.Text = value; } }
        //public string Version { set { _label2.Text = value; } }
        //public string HlelNumber { set { _label3.Text = value; } }
        //public string SupportEmail { set { _label4.Text = value; } }
        //public string Company { set { _label5.Text = value; } }
        //public string Copyright { set { _label6.Text = value; } }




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
            _closeButton.Click += (_, _) => DialogResult = DialogResult.OK;



            Assembly UiAssembly = typeof(InfoView).Assembly;
            string UiName = UiAssembly.GetName().Name;
            string UiInformationalVersion = UiAssembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion;
            string UiAuthors = UiAssembly.GetCustomAttribute<AssemblyCompanyAttribute>().Company;
            string UiCopyright = UiAssembly.GetCustomAttribute<AssemblyCopyrightAttribute>().Copyright;

            Assembly CommonAssembly = typeof(SerialConnection).Assembly;
            string CommonName = CommonAssembly.GetName().Name;
            string CommonInformationalVersion = CommonAssembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion;
            string CommonAuthors = CommonAssembly.GetCustomAttribute<AssemblyCompanyAttribute>().Company;
            string CommonCopyright = CommonAssembly.GetCustomAttribute<AssemblyCopyrightAttribute>().Copyright;

            string ProductName = "ProfiConfig";
            string HlelNumber = "12334";

            _infoTextBox.Text = $"{ProductName} / {HlelNumber}\r\n" +
                                $"\r\n" +
                                $"User interface:\r\n" +
                                $"===============\r\n" +
                                $"{UiName}\r\n" +
                                $"{UiInformationalVersion}\r\n" +
                                $"{UiAuthors}\r\n" +
                                $"{UiCopyright}\r\n" +
                                $"Library:\r\n" +
                                $"===============\r\n" +
                                $"{CommonName}\r\n" +
                                $"{CommonInformationalVersion}\r\n" +
                                $"{CommonAuthors}\r\n" +
                                $"{CommonCopyright}";

            // Make sure that both assemblies are in sync.
            Debug.Assert(UiInformationalVersion == CommonInformationalVersion);
            Debug.Assert(UiAuthors == CommonAuthors);
            Debug.Assert(UiCopyright == CommonCopyright);

            // Handle the HelpRequested event, stop it from bubbling up.
            HelpRequested += (_, hlpevent) => hlpevent.Handled = true;
        }
    }
}
