using System.Drawing.Drawing2D;
using System.ComponentModel;

namespace CopyKeys
{
    public class ToggleSwitch : Control
    {
        private bool isOn = false;
        private float togglePosition = 0;
        private System.Windows.Forms.Timer animationTimer;
        private const int AnimationSpeed = 2;

        public event EventHandler? ToggledChanged;

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool Checked
        {
            get => isOn;
            set
            {
                if (isOn != value)
                {
                    isOn = value;
                    targetPosition = isOn ? Width - Height : 0;
                    animationTimer.Start();
                    ToggledChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        private float targetPosition = 0;

        public ToggleSwitch()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | 
                     ControlStyles.OptimizedDoubleBuffer, true);
            Size = new Size(140, 35);
            Cursor = Cursors.Hand;

            animationTimer = new System.Windows.Forms.Timer();
            animationTimer.Interval = 10;
            animationTimer.Tick += AnimationTimer_Tick;
        }

        private void AnimationTimer_Tick(object? sender, EventArgs e)
        {
            if (Math.Abs(togglePosition - targetPosition) < 1)
            {
                togglePosition = targetPosition;
                animationTimer.Stop();
            }
            else
            {
                togglePosition += (targetPosition - togglePosition) / 3;
            }
            Invalidate();
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Checked = !Checked;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int switchWidth = 50;
            int switchHeight = Height - 4;
            int switchX = Width - switchWidth - 2;
            int switchY = 2;

            Color trackColor = isOn ? Color.FromArgb(76, 175, 80) : Color.FromArgb(189, 189, 189);
            Color circleColor = Color.White;
            Color textColor = Color.FromArgb(66, 66, 66);

            using (GraphicsPath trackPath = GetRoundedRect(new Rectangle(switchX, switchY, switchWidth, switchHeight), switchHeight / 2))
            {
                using (SolidBrush trackBrush = new SolidBrush(trackColor))
                {
                    e.Graphics.FillPath(trackBrush, trackPath);
                }
            }

            int circleSize = switchHeight - 4;
            int circleY = switchY + 2;
            float relativeTogglePosition = (togglePosition / (Width - Height)) * (switchWidth - circleSize - 4);
            int circleX = switchX + (int)relativeTogglePosition + 2;

            using (GraphicsPath circlePath = GetRoundedRect(new Rectangle(circleX, circleY, circleSize, circleSize), circleSize / 2))
            {
                using (SolidBrush circleBrush = new SolidBrush(circleColor))
                {
                    e.Graphics.FillPath(circleBrush, circlePath);
                }

                using (Pen shadowPen = new Pen(Color.FromArgb(50, 0, 0, 0), 1))
                {
                    e.Graphics.DrawPath(shadowPen, circlePath);
                }
            }

            string text = isOn ? "Oscuro" : "Claro";
            using (Font font = new Font("Segoe UI", 9F, FontStyle.Bold))
            {
                using (SolidBrush textBrush = new SolidBrush(textColor))
                {
                    SizeF textSize = e.Graphics.MeasureString(text, font);
                    float textX = 8;
                    float textY = (Height - textSize.Height) / 2;
                    e.Graphics.DrawString(text, font, textBrush, textX, textY);
                }
            }
        }

        private GraphicsPath GetRoundedRect(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            GraphicsPath path = new GraphicsPath();

            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                animationTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
