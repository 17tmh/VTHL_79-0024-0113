using System;
using System.Windows.Forms;

namespace ProfiConfig.View.Utils
{
    public static class TextBoxExtensionMethods
    {
        public static void AppendLineThreadSafe(this TextBox textBox, string s, bool runAsync)
        {
            Action<string> appendLineAction = new(x => textBox.AppendText(x + Environment.NewLine));
            textBox.RunActionThreadSafe(appendLineAction, s, runAsync);
        }

        public static void AppendThreadSafe(this TextBox textBox, string s, bool runAsync)
        {
            Action<string> appendAction = new(x => textBox.AppendText(x));
            textBox.RunActionThreadSafe(appendAction, s, runAsync);
        }

        public static void ClearThreadSafe(this TextBox textBox, bool runAsync)
        {
            Action clearAction = new(() => textBox.Text = String.Empty);
            textBox.RunActionThreadSafe(clearAction, runAsync);
        }

        public static void ScrollToEnd(this TextBox textBox)
        {
            textBox.SelectionStart = textBox.Text.Length;
            textBox.ScrollToCaret();
        }

        public static void ScrollToEndThreadSafe(this TextBox textBox, bool runAsync)
        {
            Action scrollToEndAction = new(() => textBox.ScrollToEnd());
            textBox.RunActionThreadSafe(scrollToEndAction, runAsync);
        }

        public static void SetText(this TextBox textBox, string text)
        {
            textBox.Text = text;
        }

        public static void SetTextThreadSafe(this TextBox textBox, string text, bool runAsync)
        {
            Action<string> setTextAction = new(t => textBox.SetText(t));
            textBox.RunActionThreadSafe(setTextAction, text, runAsync);
        }
    }
}
