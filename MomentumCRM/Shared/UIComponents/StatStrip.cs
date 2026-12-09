using System;
using System.Drawing;
using System.Windows.Forms;
using MomentumCRM.Helpers;

namespace MomentumCRM.UIComponents
{
    // The row of number cards at the top of the Dashboard. Each has a colored bar, a caption, a number and a note.
    public class StatStrip : Control
    {
        private string[] _captions = new string[0];
        private string[] _values = new string[0];
        private string[] _notes = new string[0];
        private Color[] _colors = new Color[0];
        private int _hover = -1;

        // Raised with the index of the card that was clicked. When nobody listens, the cards are not clickable.
        public event Action<int> ItemClicked;

        public StatStrip()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        public void SetItems(string[] captions, string[] values, string[] notes, Color[] colors)
        {
            _captions = captions;
            _values = values;
            _notes = notes;
            _colors = colors;
            Invalidate();
        }

        private int IndexAt(int x)
        {
            int count = _captions.Length;
            if (count == 0) return -1;
            int index = x / (Width / count);
            return index >= 0 && index < count ? index : -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int index = ItemClicked != null ? IndexAt(e.X) : -1;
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
            int index = IndexAt(e.X);
            if (e.Button == MouseButtons.Left && index >= 0 && ItemClicked != null) ItemClicked(index);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Painter.Prepare(g);
            g.Clear(Parent != null ? Parent.BackColor : Theme.PageBackground);
            Painter.FillRounded(g, new Rectangle(0, 0, Width - 1, Height - 1), 12, Color.White, Theme.Border);

            int count = _captions.Length;
            if (count == 0) return;

            int cell = Width / count;
            for (int i = 0; i < count; i++)
            {
                int x = i * cell;
                if (i == _hover)
                    Painter.FillRounded(g, new Rectangle(x + 4, 4, cell - 8, Height - 9), 10, Theme.Frost, Color.Empty);
                if (i > 0)
                    using (var pen = new Pen(Theme.Border)) g.DrawLine(pen, x, 18, x, Height - 18);

                Painter.FillRounded(g, new Rectangle(x + 20, 20, 4, Height - 40), 2, _colors[i], Color.Empty);
                Painter.DrawText(g, _captions[i], F.R(8.5f), Theme.StormBlue, new Rectangle(x + 36, 14, cell - 44, 18), StringAlignment.Near, StringAlignment.Center);
                Painter.DrawText(g, _values[i], F.M(21f), Theme.InkBlue, new Rectangle(x + 36, 32, cell - 36 - 22, 36), StringAlignment.Far, StringAlignment.Center);   // numbers sit at the right edge of their card
                Painter.DrawText(g, _notes[i], F.R(8f), Theme.StormBlue, new Rectangle(x + 36, 70, cell - 44, 18), StringAlignment.Near, StringAlignment.Center);
            }
        }
    }
}