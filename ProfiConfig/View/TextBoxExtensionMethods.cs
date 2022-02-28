using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProfiConfig.View
{
    public static class TextBoxExtensionMethods
    {
        public static void AppendLineThreadSafe(this TextBox textBox, string s, bool runAsync)
        {
            Action<string> appendLineAction = new Action<string>(x => textBox.AppendText(x + Environment.NewLine));
            textBox.RunActionThreadSafe<string>(appendLineAction, s, runAsync);
        }

        public static void AppendThreadSafe(this TextBox textBox, string s, bool runAsync)
        {
            Action<string> appendAction = new Action<string>(x => textBox.AppendText(x));
            textBox.RunActionThreadSafe<string>(appendAction, s, runAsync);
        }

        public static void ClearThreadSafe(this TextBox textBox, bool runAsync)
        {
            Action clearAction = new Action(() => textBox.Text = String.Empty);
            textBox.RunActionThreadSafe(clearAction, runAsync);
        }
    }
}
