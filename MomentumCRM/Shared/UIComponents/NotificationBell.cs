using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MomentumCRM.Helpers;

namespace MomentumCRM.UIComponents
{
    // The bell in the top bar. Shows how many notices are waiting for the Admin; clicking it opens them.
    public class NotificationBell : Control
    {
        private int _count;
        private bool _hover;

        public int Count
        {
            get { return _count; }
            set { _count = Math.Max(0, value); Invalidate(); }
        }

        public NotificationBell()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            Size = new Size(44, 40);
            Cursor = Cursors.Hand;
            BackColor = Color.White;
            Margin = new Padding(0, 0, 8, 0);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (_hover) Painter.FillRounded(g, new Rectangle(2, 2, Width - 4, Height - 4), 10, Theme.Frost, Color.Empty);

            // the bell, drawn in a 32 x 32 box in the middle
            float ox = (Width - 32) / 2f, oy = (Height - 32) / 2f;
            using (var pen = new Pen(_count > 0 ? Theme.InkBlue : Theme.StormBlue, 1.9f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round })
            using (var path = new GraphicsPath())
            {
                path.AddArc(ox + 8, oy + 5, 16, 16, 180, 180);
                path.AddLine(ox + 24, oy + 13, ox + 26.5f, oy + 22);
                path.AddLine(ox + 26.5f, oy + 22, ox + 5.5f, oy + 22);
                path.AddLine(ox + 5.5f, oy + 22, ox + 8, oy + 13);
                path.CloseFigure();
                g.DrawPath(pen, path);
                g.DrawLine(pen, ox + 16, oy + 2.5f, ox + 16, oy + 5);
                g.DrawArc(pen, ox + 12.5f, oy + 22, 7, 6, 0, 180);
            }

            if (_count > 0)
            {
                string text = _count > 9 ? "9+" : _count.ToString();
                int w = text.Length > 1 ? 22 : 18;
                var badge = new Rectangle(Width / 2 + 3, 3, w, 18);
                Painter.FillRounded(g, badge, 9, Color.FromArgb(224, 82, 94), BackColor);
                Painter.DrawText(g, text, F.B(8f), Color.White, badge, StringAlignment.Center, StringAlignment.Center);
            }
        }
    }
}
