using System;
using System.Drawing;
using System.Windows.Forms;
using MomentumCRM.Helpers;

namespace MomentumCRM.UIComponents
{
    // One sidebar menu item: white on royal blue when active, baby blue when not
    public class NavButton : Control
    {
        private bool _active;
        private bool _hover;
        private int _badge;

        // A small number on the right, like the pending count on Content Requests. 0 hides it.
        public int Badge
        {
            get { return _badge; }
            set { _badge = value; Invalidate(); }
        }

        public bool Active
        {
            get { return _active; }
            set { _active = value; Invalidate(); }
        }

        public NavButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Navy;
            Cursor = Cursors.Hand;
            Size = new Size(216, 42);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Painter.Prepare(g);
            g.Clear(BackColor);

            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            if (_active) Painter.FillRounded(g, r, 8, Theme.Base, Color.Empty);
            else if (_hover) Painter.FillRounded(g, r, 8, Theme.MarineBlue, Color.Empty);

            var textArea = new Rectangle(16, 0, Width - 24, Height);
            Painter.DrawText(g, Text, F.M(10.5f), _active ? Color.White : Theme.BabyBlue,
                             textArea, StringAlignment.Near, StringAlignment.Center);

            if (_badge > 0)
            {
                var pill = new Rectangle(Width - 14 - 30, (Height - 20) / 2, 30, 20);
                Painter.FillRounded(g, pill, 10, _active ? Theme.Azure : Theme.MarineBlue, Color.Empty);
                Painter.DrawText(g, _badge > 99 ? "99+" : _badge.ToString(), F.B(8.5f), Color.White,
                                 pill, StringAlignment.Center, StringAlignment.Center);
            }
        }
    }
}