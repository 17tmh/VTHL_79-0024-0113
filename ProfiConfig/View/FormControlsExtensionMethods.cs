using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProfiConfig.View
{
    public static class FormControlsExtensionMethods
    {
        public static void AppendLineThreadSafe(this TextBox textBox, string s)
        {
            if (textBox.InvokeRequired)
            {
                textBox.Invoke(new Action<TextBox, string>(AppendLineThreadSafe), textBox, s);
            }
            else
            {
                textBox.AppendText(s + Environment.NewLine);
            }
        }

        public static void AppendThreadSafe(this TextBox textBox, string s)
        {
            if (textBox.InvokeRequired)
            {
                textBox.Invoke(new Action<TextBox, string>(AppendThreadSafe), textBox, s);
            }
            else
            {
                textBox.AppendText(s);
            }
        }

        public static void ClearThreadSafe(this TextBox textBox)
        {
            if (textBox.InvokeRequired)
            {
                textBox.Invoke(new Action<TextBox>(ClearThreadSafe), textBox);
            }
            else
            {
                textBox.Text = String.Empty;
            }
        }

        public static void SetEnablePropertyThreadSafe(this Control control, bool value)
        {
            if (control.InvokeRequired)
            {
                control.Invoke(new Action<Control, bool>(SetEnablePropertyThreadSafe), control, value);
            }
            else
            {
                control.Enabled = value;
            }
        }
    }
}
