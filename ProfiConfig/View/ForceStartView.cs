using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProfiConfig.View
{
    public partial class ForceStartView : Form
    {
        private TaskCompletionSource<bool> _tcs = new TaskCompletionSource<bool>();

        public ForceStartView()
        {
            InitializeComponent();
            CenterToParent();

            label1.Text = "If the module is already in the bootloader,\r\nyou can click the button.\r\n\r\n" +
                          "Otherwise, restart the module to\r\ncontinue automatically.";

            _forceStartButton.Click += (_, _) => _tcs.TrySetResult(true);
        }

        public async Task<bool> MyShow()
        {
            Show();
            bool result = await _tcs.Task;
            Close();
            return result;
        }

        public void MyClose() => _tcs.TrySetResult(false);
    }
}
