using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProfiConfig.View
{
    public static class ControlExtensionMethods
    {
        public static void SetEnablePropertyThreadSafe(this Control control, bool value, bool runAsync)
        {
            Action<bool> setEnablePropertyAction = new Action<bool>(x => control.Enabled = x);
            control.RunActionThreadSafe<bool>(setEnablePropertyAction, value, runAsync);
        }

        public static void RunActionThreadSafe(this Control control, Action controlAction, bool runAsync)
        {
            if (control.InvokeRequired)
            {
                if (runAsync)
                {
                    control.BeginInvoke(controlAction);
                }
                else
                {
                    control.Invoke(controlAction);
                }
            }
            else
            {
                controlAction();
            }
        }

        public static void RunActionThreadSafe<T>(this Control control, Action<T> controlAction, T arg1, bool runAsync)
        {
            if (control.InvokeRequired)
            {
                if (runAsync)
                {
                    control.BeginInvoke(controlAction, arg1);
                }
                else
                {
                    control.Invoke(controlAction, arg1);
                }
            }
            else
            {
                controlAction(arg1);
            }
        }

        public static void RunActionThreadSafe<T1, T2>(this Control control, Action<T1, T2> controlAction, T1 arg1, T2 arg2,  bool runAsync)
        {
            if (control.InvokeRequired)
            {
                if (runAsync)
                {
                    control.BeginInvoke(controlAction, arg1, arg2);
                }
                else
                {
                    control.Invoke(controlAction, arg1, arg2);
                }
            }
            else
            {
                controlAction(arg1, arg2);
            }
        }
    }
}
