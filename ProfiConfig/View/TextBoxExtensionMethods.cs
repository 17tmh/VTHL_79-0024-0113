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
        public static void AppendLineThreadSafe(this TextBox textBox, string str, bool runAsync)
        {
            string strWithNewLine = str + Environment.NewLine;
            Action<string> appendLineAction = new Action<string>(textBox.AppendText);
            textBox.RunActionThreadSafe<string>(appendLineAction, strWithNewLine, runAsync);
        }

        public static void AppendThreadSafe(this TextBox textBox, string str, bool runAsync)
        {
            Action<string> appendAction = new Action<string>(textBox.AppendText);
            textBox.RunActionThreadSafe<string>(appendAction, str, runAsync);
        }

        public static void ClearThreadSafe(this TextBox textBox, bool runAsync)
        {
            Action clearAction = new Action(() => textBox.Text = String.Empty);
            textBox.RunActionThreadSafe(clearAction, runAsync);
        }
    }
}
