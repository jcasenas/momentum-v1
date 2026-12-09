using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using MomentumCRM.Helpers;

namespace MomentumCRM.UIComponents
{
    public enum ButtonKind
    {
        Primary,
        Outline,
        Danger
    }

    public class StyledButton : Button
    {
        private bool _hover;

        public ButtonKind Kind { get; set; }

        public StyledButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            Cursor = Cursors.Hand;
            Font = F.B(10.5f);
            Height = 38;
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
            // DESIGNER FIX
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                e.Graphics.Clear(BackColor);
                TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            Painter.Prepare(e.Graphics);
            e.Graphics.Clear(Parent != null ? Parent.BackColor : Theme.White);
            Painter.DrawButton(e.Graphics, new Rectangle(0, 0, Width - 1, Height - 1), Text, Kind, _hover, Enabled, Font);
        }
    }
}