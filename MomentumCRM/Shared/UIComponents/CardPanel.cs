using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MomentumCRM.Helpers;

namespace MomentumCRM.UIComponents
{
    public class CardPanel : Panel
    {
        public int Radius { get; set; }
        public int HeaderHeight { get; set; }
        public Color HeaderColor { get; set; }
        public Color BorderColor { get; set; }

        public CardPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            Radius = 12;
            HeaderColor = Theme.Navy;
            BorderColor = Theme.Border;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // DESIGNER FIX: Don't use custom Painter while in VS Designer
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                e.Graphics.Clear(BackColor);
                if (HeaderHeight > 0)
                {
                    using (var brush = new SolidBrush(HeaderColor))
                        e.Graphics.FillRectangle(brush, 0, 0, Width, HeaderHeight);
                }
                return;
            }

            Graphics g = e.Graphics;
            Painter.Prepare(g);
            g.Clear(Parent != null ? Parent.BackColor : Theme.PageBackground);

            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Painter.RoundedRect(r, Radius))
            {
                using (var fill = new SolidBrush(BackColor)) g.FillPath(fill, path);

                if (HeaderHeight > 0)
                {
                    GraphicsState state = g.Save();
                    g.SetClip(path, CombineMode.Intersect);
                    using (var header = new SolidBrush(HeaderColor))
                        g.FillRectangle(header, 0, 0, Width, HeaderHeight);
                    g.Restore(state);
                }

                using (var pen = new Pen(BorderColor)) g.DrawPath(pen, path);
            }
        }
    }
}