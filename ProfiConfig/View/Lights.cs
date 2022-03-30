using ProfiConfig.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProfiConfig.View
{
    public partial class Lights : UserControl
    {
        public enum LightsColor
        {
            Green,
            Red
        }

        private const int LightsPadding = 5;

        private SolidBrush _greyBrush = new SolidBrush(Color.Gray);
        private SolidBrush _greenBrush = new SolidBrush(Color.Green);
        private SolidBrush _redBrush = new SolidBrush(Color.Crimson);

        private Rectangle _rectForGreen;
        private Rectangle _rectForRed;
        
        private LightsColor _currentColor;

        public Lights()
        {
            InitializeComponent();
        }

        public void SetCurrentColor(LightsColor color)
        {
            _currentColor = color;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            _rectForGreen.X = 0 + LightsPadding;
            _rectForGreen.Y = 0 + LightsPadding;
            _rectForGreen.Width = Width / 2 - 2 * LightsPadding;
            _rectForGreen.Height = Height - 2 * LightsPadding;

            _rectForRed.X = Width / 2 + LightsPadding;
            _rectForRed.Y = 0 + LightsPadding;
            _rectForRed.Width = Width / 2 - 2 * LightsPadding;
            _rectForRed.Height = Height - 2 * LightsPadding;

            switch (_currentColor)
            {
                case LightsColor.Green:
                    e.Graphics.FillEllipse(_greenBrush, _rectForGreen);
                    e.Graphics.FillEllipse(_greyBrush, _rectForRed);
                    break;
                case LightsColor.Red:
                    e.Graphics.FillEllipse(_greyBrush, _rectForGreen);
                    e.Graphics.FillEllipse(_redBrush, _rectForRed);
                    break;
                default:
                    throw new UnreachableCodeException();
            }

        }

    }
}
