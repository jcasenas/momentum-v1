using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using MomentumCRM.Helpers;

namespace MomentumCRM.UIComponents
{
    // The tab row used across the system: text tabs on the page background with a blue line under the open one.
    // Sits between a screen's heading and its content. Counts are optional and shown as "Name (3)".
    public class PageTabs : Control
    {
        private string[] _names = new string[0];
        private int[] _counts;
        private Rectangle[] _rects = new Rectangle[0];
        private int _selected;
        private int _hover = -1;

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

        public PageTabs()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Theme.PageBackground;
            Dock = DockStyle.Top;
            Height = 46;
        }

        // counts may be null for tabs without numbers
        public void SetTabs(string[] names, int[] counts)
        {
            _names = names ?? new string[0];
            _counts = counts;
            if (_selected >= _names.Length) _selected = 0;
            Invalidate();
        }

        private string TextOf(int i)
        {
            return _counts != null && i < _counts.Length ? _names[i] + " (" + _counts[i] + ")" : _names[i];
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // In the Visual Studio designer, show sample tabs so the strip can be seen and placed
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
            {
                PaintDesignTime(e.Graphics);
                return;
            }

            Graphics g = e.Graphics;
            Painter.Prepare(g);

            _rects = new Rectangle[_names.Length];
            int x = 24;
            for (int i = 0; i < _names.Length; i++)
            {
                int width = TextRenderer.MeasureText(TextOf(i), F.B(10.5f)).Width + 36;   // measured bold, so the selected tab never changes size
                _rects[i] = new Rectangle(x, 0, width, Height);
                x += width + 8;
            }

            using (var pen = new Pen(Theme.Border)) g.DrawLine(pen, 0, Height - 1, Width, Height - 1);

            for (int i = 0; i < _names.Length; i++)
            {
                bool open = i == _selected;
                Color color = open ? Theme.Base : i == _hover ? Theme.InkBlue : Theme.StormBlue;
                Painter.DrawText(g, TextOf(i), open ? F.B(10.5f) : F.M(10.5f), color, _rects[i], StringAlignment.Center, StringAlignment.Center);
                if (open)
                    using (var brush = new SolidBrush(Theme.Base))
                        g.FillRectangle(brush, _rects[i].X, Height - 3, _rects[i].Width, 3);
            }
        }

        // Plain drawing with fixed colors, so it never depends on anything that is only set up while the app runs
        private void PaintDesignTime(Graphics g)
        {
            string[] sample = _names.Length > 0 ? _names : new[] { "Retainers (0)", "Contracts (0)", "Tiers (0)" };
            using (var font = new Font("Segoe UI", 10.5F, FontStyle.Bold))
            using (var rule = new Pen(Color.FromArgb(226, 231, 245)))
            using (var blue = new SolidBrush(Color.FromArgb(48, 92, 222)))
            {
                g.DrawLine(rule, 0, Height - 1, Width, Height - 1);
                int x = 24;
                for (int i = 0; i < sample.Length; i++)
                {
                    int w = TextRenderer.MeasureText(sample[i], font).Width + 36;
                    var rect = new Rectangle(x, 0, w, Height);
                    TextRenderer.DrawText(g, sample[i], font, rect,
                        i == 0 ? Color.FromArgb(48, 92, 222) : Color.FromArgb(104, 117, 156),
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    if (i == 0) g.FillRectangle(blue, rect.X, Height - 3, rect.Width, 3);
                    x += w + 8;
                }
            }
        }

        private int IndexAt(Point p)
        {
            for (int i = 0; i < _rects.Length; i++)
                if (_rects[i].Contains(p)) return i;
            return -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int index = IndexAt(e.Location);
            Cursor = index >= 0 ? Cursors.Hand : Cursors.Default;
            if (index != _hover) { _hover = index; Invalidate(); }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            Cursor = Cursors.Default;
            if (_hover != -1) { _hover = -1; Invalidate(); }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            int index = IndexAt(e.Location);
            if (e.Button == MouseButtons.Left && index >= 0) SelectedIndex = index;
        }
    }
}