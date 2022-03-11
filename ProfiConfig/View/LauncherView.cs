using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProfiConfig.View
{
    public partial class LauncherView : Form
    {
        private TaskCompletionSource<bool> _tcs = new TaskCompletionSource<bool>();

        public LauncherView()
        {
            InitializeComponent();
            CenterToParent();

            label1.Text = "If the module is already in the bootloader,\r\nyou can click the button.\r\n\r\n" +
                          "Otherwise, restart the module to\r\ncontinue automatically.";

            _forceStartButton.Click += (_, _) => _tcs.TrySetResult(true);
        }

        public async Task<bool> StartByForce()
        {
            Show();
            bool result = await _tcs.Task;
            Close();
            return result;
        }

        public void Abort() => _tcs.TrySetResult(false);
    }
}
