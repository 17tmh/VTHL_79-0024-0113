using ProfiConfig.Common.Exceptions;
using System.Drawing;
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

        private readonly SolidBrush _greyBrush = new(Color.Gray);
        private readonly SolidBrush _greenBrush = new(Color.Green);
        private readonly SolidBrush _redBrush = new(Color.Crimson);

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
