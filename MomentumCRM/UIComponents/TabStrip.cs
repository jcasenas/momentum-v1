using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using MomentumCRM.Helpers;

namespace MomentumCRM.UIComponents
{
    public class TabStrip : Control
    {
        private string[] _names = new string[0];
        private int[] _counts = new int[0];
        private Rectangle[] _tabs = new Rectangle[0];
        private int _selected;

        public event EventHandler SelectedIndexChanged;

        public int SelectedIndex
        {
            get { return _selected; }
            set
            {
                if (_selected == value) return;
                _selected = value;
                Invalidate();
                EventHandler handler = SelectedIndexChanged;
                if (handler != null) handler(this, EventArgs.Empty);
            }
        }

        public TabStrip()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
        }

        public void SetTabs(string[] names, int[] counts)
        {
            _names = names;
            _counts = counts;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            Graphics g = e.Graphics;
            Painter.Prepare(g);

            Font font = F.M(10.5f);
            _tabs = new Rectangle[_names.Length];
            int x = 8;

            for (int i = 0; i < _names.Length; i++)
            {
                bool selected = i == _selected;
                int textWidth;
                using (var format = StringFormat.GenericTypographic)
                    textWidth = (int)Math.Ceiling(g.MeasureString(_names[i], font, 400, format).Width);

                // INCREASED SPACING HERE
                int width = textWidth + 12 + 26;
                var tab = new Rectangle(x, 0, width, Height);
                _tabs[i] = tab;

                // INCREASED TEXT AREA WIDTH
                var textArea = new Rectangle(x, 0, textWidth + 12, Height - 4);
                Painter.DrawText(g, _names[i], font, selected ? Color.White : Theme.BabyBlue,
                                 textArea, StringAlignment.Near, StringAlignment.Center);

                var badge = new Rectangle(x + textWidth + 16, (Height - 4 - 20) / 2, 22, 20);
                Painter.FillRounded(g, badge, 10, selected ? Theme.Base : Theme.MarineBlue, Color.Empty);
                Painter.DrawText(g, _counts[i].ToString(), F.B(8.5f), Color.White,
                                 badge, StringAlignment.Center, StringAlignment.Center);

                if (selected)
                {
                    using (var brush = new SolidBrush(Theme.Base))
                        g.FillRectangle(brush, x, Height - 3, width - 4, 3);
                }

                x += width + 24; // INCREASED GAP BETWEEN TABS
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            for (int i = 0; i < _tabs.Length; i++)
            {
                if (_tabs[i].Contains(e.Location))
                {
                    SelectedIndex = i;
                    return;
                }
            }
        }
    }
}