using ProfiConfig.Utils.Exceptions;

namespace ProfiConfig.WinForms.View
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

        private Rectangle _rectangleGreen;
        private Rectangle _rectangleRed;

        private LightsColor _currentColor;

        public Lights()
        {
            InitializeComponent();

            _rectangleGreen.X = 0 + LightsPadding;
            _rectangleGreen.Y = 0 + LightsPadding;
            _rectangleGreen.Width = Width / 2 - 2 * LightsPadding;
            _rectangleGreen.Height = Height - 2 * LightsPadding;

            _rectangleRed.X = Width / 2 + LightsPadding;
            _rectangleRed.Y = 0 + LightsPadding;
            _rectangleRed.Width = Width / 2 - 2 * LightsPadding;
            _rectangleRed.Height = Height - 2 * LightsPadding;
        }

        public void SetCurrentColor(LightsColor color)
        {
            _currentColor = color;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            switch (_currentColor)
            {
                case LightsColor.Green:
                    e.Graphics.FillEllipse(_greenBrush, _rectangleGreen);
                    e.Graphics.FillEllipse(_greyBrush, _rectangleRed);
                    break;
                case LightsColor.Red:
                    e.Graphics.FillEllipse(_greyBrush, _rectangleGreen);
                    e.Graphics.FillEllipse(_redBrush, _rectangleRed);
                    break;
                default:
                    break;
                    // TODO: Experienced problems with Vidsual Studio Designer because this is from another (not directly referenced?) project...
                    throw new UnreachableCodeException();
            }

        }

    }
}
