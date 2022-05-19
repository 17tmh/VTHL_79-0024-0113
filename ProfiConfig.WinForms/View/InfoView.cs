using ProfiConfig.Common.Services;
using ProfiConfig.Utils;

namespace ProfiConfig.WinForms.View
{
    public partial class InfoView : Form
    {
        public InfoView()
        {
            InitializeComponent();

            _copyButton.Click += (_, _) => Clipboard.SetText(_infoTextBox.Text);
            _closeButton.Click += (_, _) => DialogResult = DialogResult.OK;

            GenerateInfoText();
        }

        private void GenerateInfoText()
        {
            string ProductName = Common.Properties.Resources.ProductName;
            string HlelNumber = Common.Properties.Resources.ProductHlelNumber;
            string SupportInfo = Common.Properties.Resources.ProductSupportInfo;

            Misc.GetAssemblyMetadata(typeof(MainView), out string UiName,
                                                       out string UiInformationalVersion,
                                                       out string UiAuthors,
                                                       out string UiCopyright);

            Misc.GetAssemblyMetadata(typeof(NewModuleService), out string CommonName,
                                                               out string CommonInformationalVersion,
                                                               out string CommonAuthors,
                                                               out string CommonCopyright);

            Misc.GetAssemblyMetadata(typeof(Misc), out string UtilsName,
                                                   out string UtilsInformationalVersion,
                                                   out string UtilsAuthors,
                                                   out string UtilsCopyright);

            _infoTextBox.Text = $"Product Name: {ProductName}\r\n" +
                                $"Product HL-EL-Number: {HlelNumber}\r\n" +
                                $"Contact {SupportInfo} for support.\r\n" +
                                $"\r\n" +
                                $"Application:\r\n" +
                                $"===============\r\n" +
                                $"{UiName}\r\n" +
                                $"Version: {UiInformationalVersion}\r\n" +
                                $"{UiAuthors}\r\n" +
                                $"{UiCopyright}\r\n" +
                                $"\r\n" +
                                $"Class libraries:\r\n" +
                                $"===============\r\n" +
                                $"{CommonName}\r\n" +
                                $"Version: {CommonInformationalVersion}\r\n" +
                                $"{CommonAuthors}\r\n" +
                                $"{CommonCopyright}\r\n" +
                                $"\r\n" +
                                $"{UtilsName}\r\n" +
                                $"Version: {UtilsInformationalVersion}\r\n" +
                                $"{UtilsAuthors}\r\n" +
                                $"{UtilsCopyright}";
        }
    }
}
