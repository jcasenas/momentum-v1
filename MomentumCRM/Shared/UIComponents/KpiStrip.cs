using System.Drawing;
using System.Windows.Forms;
using MomentumCRM.Helpers;

namespace MomentumCRM.UIComponents
{
    // A white card with a few numbers side by side ("Collected this month / Awaiting payment / Last recorded")
    public class KpiStrip : Control
    {
        private string[] _captions = new string[0];
        private string[] _values = new string[0];

        public KpiStrip()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        public void SetItems(string[] captions, string[] values)
        {
            _captions = captions;
            _values = values;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Painter.Prepare(g);
            g.Clear(Parent != null ? Parent.BackColor : Theme.PageBackground);
            Painter.FillRounded(g, new Rectangle(0, 0, Width - 1, Height - 1), 12, Color.White, Theme.Border);

            int count = _captions.Length;
            if (count == 0) return;

            int cellWidth = Width / count;
            for (int i = 0; i < count; i++)
            {
                int x = i * cellWidth;
                if (i > 0)
                    using (var pen = new Pen(Theme.Border)) g.DrawLine(pen, x, 16, x, Height - 16);

                var caption = new Rectangle(x + 24, 14, cellWidth - 32, 20);
                var value = new Rectangle(x + 24, 36, cellWidth - 32, Height - 46);
                Painter.DrawText(g, _captions[i], F.R(9f), Theme.StormBlue, caption, StringAlignment.Near, StringAlignment.Center);
                Painter.DrawText(g, _values[i], F.M(15f), Theme.InkBlue, value, StringAlignment.Near, StringAlignment.Near);
            }
        }
    }
}