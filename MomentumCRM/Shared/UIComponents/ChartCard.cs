using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using MomentumCRM.Helpers;

namespace MomentumCRM.UIComponents
{
    public enum ChartKind
    {
        Line,    // dotted line chart over time: a dot and the value on every point (content output)
        Donut,   // share of a total (platforms)
        HBar,    // horizontal bars, one per step (workflow bottlenecks)
        Bars,    // vertical bars with a target line (revenue vs target)
        Rows,    // a short list, optionally with a bar under each row
        Countdown, // days left until a date: one bar per item, colored by urgency (expiring contracts)
        Pie      // a pie with a legend of counts and percentages (customers by status)
    }

    // A white card with a small heading and one chart, drawn with GDI+. Set the fields, then call Invalidate().
    public class ChartCard : Control
    {
        public string Eyebrow = "";
        public string Title = "";
        public string BigText = "";          // the big number at the top right
        public string SubText = "";
        public ChartKind Kind;
        public string[] Labels = new string[0];
        public double[] Values = new double[0];
        public string[] RightTexts = new string[0];     // Rows: text at the right of each row
        public Color[] Colors;                           // Donut and Rows: one color per item
        public double Target;                            // Bars: the target line
        public string TargetLabel = "";
        public string CenterText = "";                   // Donut: the number in the middle
        public string CenterCaption = "";
        public bool BarsInRows;
        public string Insight = "";   // one or two lines under the chart that say what the data means
        public bool Clickable;   // true: hand cursor and a highlighted border on hover; handle the normal Click event
        private bool _hover;
        public double BarMax;   // when above 0, the bar width in Rows is measured against this (e.g. 100 for percentages)

        public ChartCard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        private static readonly Color[] DefaultColors =
        {
            ColorTranslator.FromHtml("#305CDE"), ColorTranslator.FromHtml("#8E5BD1"),
            ColorTranslator.FromHtml("#EF6A93"), ColorTranslator.FromHtml("#C1CEF5")
        };

        private Color ColorAt(int i)
        {
            Color[] palette = Colors != null && Colors.Length > 0 ? Colors : DefaultColors;
            return palette[i % palette.Length];
        }

        private bool HasData()
        {
            if (Kind == ChartKind.Rows || Kind == ChartKind.Countdown) return Labels.Length > 0;
            return Values.Length > 0 && Values.Any(v => v > 0);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            if (!Clickable) return;
            _hover = true;
            Cursor = Cursors.Hand;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            Cursor = Cursors.Default;
            if (_hover) { _hover = false; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Painter.Prepare(g);
            g.Clear(Parent != null ? Parent.BackColor : Theme.PageBackground);
            Painter.FillRounded(g, new Rectangle(0, 0, Width - 1, Height - 1), 12, Color.White, _hover ? Theme.Base : Theme.Border);

            Painter.DrawText(g, Eyebrow.ToUpper(), F.B(7.5f), Theme.StormBlue, new Rectangle(20, 14, Width - 40, 16), StringAlignment.Near, StringAlignment.Center);
            Painter.DrawText(g, Title, F.M(11.5f), Theme.InkBlue, new Rectangle(20, 32, Width - 40, 24), StringAlignment.Near, StringAlignment.Center);
            if (BigText.Length > 0)
            {
                Painter.DrawText(g, BigText, F.M(16f), Theme.InkBlue, new Rectangle(Width - 220, 12, 200, 30), StringAlignment.Far, StringAlignment.Center);
                Painter.DrawText(g, SubText, F.R(8f), Theme.StormBlue, new Rectangle(Width - 220, 40, 200, 16), StringAlignment.Far, StringAlignment.Center);
            }

            int reserve = Insight.Length > 0 ? 40 : 0;
            var area = new Rectangle(20, 70, Width - 40, Height - 70 - 16 - reserve);
            if (area.Width < 40 || area.Height < 40) return;

            if (!HasData())
            {
                Painter.DrawText(g, "No data yet", F.R(10f), Theme.StormBlue, area, StringAlignment.Center, StringAlignment.Center);
                return;
            }

            if (Insight.Length > 0)
            {
                int top = Height - 16 - reserve + 6;
                using (var line = new Pen(Theme.Border)) g.DrawLine(line, 20, top - 6, Width - 20, top - 6);
                using (var dot = new SolidBrush(Theme.Base)) g.FillEllipse(dot, 20, top + 6, 6, 6);
                using (var brush = new SolidBrush(Theme.StormBlue))
                using (var format = new StringFormat { Trimming = StringTrimming.EllipsisWord })
                    g.DrawString(Insight, F.R(8.5f), brush, new RectangleF(32, top, Width - 52, reserve - 6), format);
            }

            switch (Kind)
            {
                case ChartKind.Line: DrawLine(g, area); break;
                case ChartKind.Donut: DrawDonut(g, area); break;
                case ChartKind.HBar: DrawHBar(g, area); break;
                case ChartKind.Bars: DrawBars(g, area); break;
                case ChartKind.Countdown: DrawCountdown(g, area); break;
                case ChartKind.Pie: DrawPie(g, area); break;
                default: DrawRows(g, area); break;
            }
        }

        // A round top for the scale: 186 -> 200, 7 -> 7
        private static double NiceMax(double max)
        {
            if (max <= 4) return 4;
            double step = Math.Pow(10, Math.Floor(Math.Log10(max)));
            return Math.Ceiling(max / step) * step;
        }

        private static string Compact(double v)
        {
            if (v >= 1000000) return (v / 1000000).ToString("0.#") + "M";
            if (v >= 1000) return (v / 1000).ToString("0.#") + "K";
            return v.ToString("0.#");
        }

        // Gridlines and the value scale, returns the drawing area
        private Rectangle DrawAxes(Graphics g, Rectangle area, double max)
        {
            var plot = new Rectangle(area.X + 36, area.Y + 4, area.Width - 40, area.Height - 28);
            for (int i = 0; i <= 2; i++)
            {
                int y = plot.Bottom - plot.Height * i / 2;
                using (var pen = new Pen(Theme.Frost)) g.DrawLine(pen, plot.X, y, plot.Right, y);
                Painter.DrawText(g, Compact(max * i / 2), F.R(7.5f), Theme.StormBlue, new Rectangle(area.X, y - 8, 32, 16), StringAlignment.Far, StringAlignment.Center);
            }
            return plot;
        }

        private void DrawLabels(Graphics g, Rectangle plot, int n, Func<int, float> xOf)
        {
            int skip = n > 8 ? 2 : 1;
            for (int i = 0; i < n; i += skip)
            {
                float x = xOf(i);
                Painter.DrawText(g, Labels[i], F.R(7.5f), Theme.StormBlue,
                                 new Rectangle((int)x - 30, plot.Bottom + 6, 60, 16), StringAlignment.Center, StringAlignment.Center);
            }
        }

        // Straight lines with a dot on every point and its value above it, so each number can be read, not estimated
        private void DrawLine(Graphics g, Rectangle area)
        {
            int n = Values.Length;
            double max = NiceMax(Values.Max() * 1.15);   // a little room above the highest point for its number
            Rectangle plot = DrawAxes(g, area, max);

            var points = new PointF[n];
            for (int i = 0; i < n; i++)
            {
                float x = n == 1 ? plot.X + plot.Width / 2f : plot.X + plot.Width * i / (float)(n - 1);
                points[i] = new PointF(x, plot.Bottom - (float)(Values[i] / max * plot.Height));
            }

            if (n >= 2)
                using (var pen = new Pen(Theme.Base, 2f) { LineJoin = LineJoin.Round }) g.DrawLines(pen, points);

            for (int i = 0; i < n; i++)
            {
                PointF p = points[i];
                using (var brush = new SolidBrush(Color.White)) g.FillEllipse(brush, p.X - 4, p.Y - 4, 8, 8);
                using (var pen = new Pen(Theme.Base, 2f)) g.DrawEllipse(pen, p.X - 4, p.Y - 4, 8, 8);

                // the value above the dot (a week with none is shown in a softer color)
                Painter.DrawText(g, Values[i].ToString("0.#"), F.M(7.5f), Values[i] > 0 ? Theme.InkBlue : Theme.StormBlue,
                                 new Rectangle((int)p.X - 16, (int)p.Y - 23, 32, 16), StringAlignment.Center, StringAlignment.Center);
            }

            DrawLabels(g, plot, n, i => points[i].X);
        }

        private void DrawDonut(Graphics g, Rectangle area)
        {
            double total = Values.Sum();
            int size = Math.Min(area.Width / 2, area.Height) - 4;
            var ring = new Rectangle(area.X + 4, area.Y + (area.Height - size) / 2, size, size);
            Rectangle arc = Rectangle.Inflate(ring, -14, -14);

            float start = -90f;
            for (int i = 0; i < Values.Length; i++)
            {
                if (Values[i] <= 0) continue;
                float sweep = (float)(360.0 * Values[i] / total);
                using (var pen = new Pen(ColorAt(i), 28f)) g.DrawArc(pen, arc, start, Math.Max(sweep - 1.5f, 0.5f));
                start += sweep;
            }

            Painter.DrawText(g, CenterText, F.M(18f), Theme.InkBlue, new Rectangle(ring.X, ring.Y + ring.Height / 2 - 22, ring.Width, 28), StringAlignment.Center, StringAlignment.Center);
            Painter.DrawText(g, CenterCaption, F.R(7.5f), Theme.StormBlue, new Rectangle(ring.X, ring.Y + ring.Height / 2 + 6, ring.Width, 16), StringAlignment.Center, StringAlignment.Center);

            // legend on the right
            int x = ring.Right + 18;
            int y = area.Y + Math.Max((area.Height - Values.Length * 26) / 2, 0);
            for (int i = 0; i < Values.Length && x + 60 < area.Right; i++)
            {
                using (var brush = new SolidBrush(ColorAt(i))) g.FillEllipse(brush, x, y + 8, 10, 10);
                Painter.DrawText(g, Labels[i], F.R(9f), Theme.InkBlue, new Rectangle(x + 18, y, area.Right - x - 66, 26), StringAlignment.Near, StringAlignment.Center);
                Painter.DrawText(g, ((int)Values[i]).ToString(), F.M(9f), Theme.StormBlue, new Rectangle(area.Right - 44, y, 44, 26), StringAlignment.Far, StringAlignment.Center);
                y += 26;
            }
        }

        // A pie: one slice per item (Values), with a legend of the label, the count and the share
        private void DrawPie(Graphics g, Rectangle area)
        {
            double total = Values.Sum();
            int size = Math.Min(area.Width / 2, area.Height) - 4;
            if (size < 20 || total <= 0) return;
            var pie = new Rectangle(area.X + 4, area.Y + (area.Height - size) / 2, size, size);

            float start = -90f;
            for (int i = 0; i < Values.Length; i++)
            {
                if (Values[i] <= 0) continue;
                float sweep = (float)(360.0 * Values[i] / total);
                using (var brush = new SolidBrush(ColorAt(i))) g.FillPie(brush, pie, start, sweep);
                if (sweep < 359.9f)
                    using (var gap = new Pen(Color.White, 2f)) g.DrawPie(gap, pie, start, sweep);   // a thin white line between slices
                start += sweep;
            }

            // legend on the right: color, label, count and share
            int x = pie.Right + 24;
            int rowH = 30;
            int y = area.Y + Math.Max((area.Height - Values.Length * rowH) / 2, 0);
            for (int i = 0; i < Values.Length && x + 80 < area.Right; i++)
            {
                using (var brush = new SolidBrush(ColorAt(i))) g.FillEllipse(brush, x, y + 10, 10, 10);
                Painter.DrawText(g, Labels[i], F.R(9.5f), Theme.InkBlue, new Rectangle(x + 18, y, area.Right - x - 18 - 90, rowH), StringAlignment.Near, StringAlignment.Center);
                string share = (int)Math.Round(Values[i] / total * 100) + "%";
                Painter.DrawText(g, ((int)Values[i]).ToString() + "  (" + share + ")", F.M(9f), Theme.StormBlue,
                                 new Rectangle(area.Right - 90, y, 90, rowH), StringAlignment.Far, StringAlignment.Center);
                y += rowH;
            }
        }

        private void DrawHBar(Graphics g, Rectangle area)
        {
            int n = Values.Length;
            int rowH = Math.Min(34, area.Height / n);
            double max = Values.Max();
            int labelW = 96;

            for (int i = 0; i < n; i++)
            {
                int y = area.Y + i * rowH;
                Painter.DrawText(g, Labels[i], F.R(8.5f), Theme.StormBlue, new Rectangle(area.X, y, labelW, rowH), StringAlignment.Near, StringAlignment.Center);

                int maxWidth = area.Width - labelW - 36;
                int width = Values[i] <= 0 ? 0 : Math.Max((int)(maxWidth * Values[i] / max), 6);

                // dark blue at the start of the pipeline, paler toward the end
                int blend = n > 1 ? 160 * i / (n - 1) : 0;
                Color color = Color.FromArgb(Math.Min(Theme.Base.R + blend * (193 - Theme.Base.R) / 160, 255),
                                             Math.Min(Theme.Base.G + blend * (206 - Theme.Base.G) / 160, 255),
                                             Math.Min(Theme.Base.B + blend * (245 - Theme.Base.B) / 160, 255));
                if (width > 0) Painter.FillRounded(g, new Rectangle(area.X + labelW, y + rowH / 2 - 8, width, 16), 5, color, Color.Empty);
                Painter.DrawText(g, ((int)Values[i]).ToString(), F.M(8.5f), Theme.InkBlue,
                                 new Rectangle(area.X + labelW + width + 6, y, 36, rowH), StringAlignment.Near, StringAlignment.Center);
            }
        }

        private void DrawBars(Graphics g, Rectangle area)
        {
            int n = Values.Length;
            double max = NiceMax(Math.Max(Values.Max(), Target));
            Rectangle plot = DrawAxes(g, area, max);

            float slot = plot.Width / (float)n;
            float barW = Math.Min(slot * 0.5f, 56f);
            for (int i = 0; i < n; i++)
            {
                float height = (float)(Values[i] / max * plot.Height);
                var bar = new RectangleF(plot.X + slot * i + (slot - barW) / 2, plot.Bottom - height, barW, height);
                if (height >= 2)
                {
                    using (var brush = new LinearGradientBrush(new RectangleF(bar.X, bar.Y, bar.Width, Math.Max(bar.Height, 1)), Theme.Azure, Theme.Base, 90f))
                        g.FillRectangle(brush, bar);
                }
            }

            // the target line
            if (Target > 0)
            {
                float y = plot.Bottom - (float)(Target / max * plot.Height);
                Color orange = ColorTranslator.FromHtml("#F0A23C");
                using (var pen = new Pen(orange, 1.5f) { DashStyle = DashStyle.Dash }) g.DrawLine(pen, plot.X, y, plot.Right, y);
                Painter.DrawText(g, TargetLabel, F.R(7.5f), orange, new Rectangle(plot.Right - 160, (int)y - 18, 160, 16), StringAlignment.Far, StringAlignment.Center);
            }

            DrawLabels(g, plot, n, i => plot.X + slot * i + slot / 2);
        }

        // Days left until a date, one bar per item (Values = days left, BarMax = the scale, Colors = urgency, RightTexts = the date).
        // The first week is shaded so the urgent ones stand out.
        private void DrawCountdown(Graphics g, Rectangle area)
        {
            int n = Labels.Length;
            double max = BarMax > 0 ? BarMax : Math.Max(Values.Length > 0 ? Values.Max() : 1, 1);
            int nameW = 120, rightW = 104, axisH = 22;
            var track = new Rectangle(area.X + nameW, area.Y, area.Width - nameW - rightW, area.Height - axisH);
            if (track.Width < 40 || track.Height < 20) return;

            int rowH = Math.Max(Math.Min(34, track.Height / Math.Max(n, 1)), 16);
            int count = Math.Min(n, Math.Max(track.Height / rowH, 1));

            // the urgent zone (the first 7 days) and the scale
            if (max > 7)
            {
                int zone = (int)(track.Width * 7 / max);
                using (var tint = new SolidBrush(Color.FromArgb(22, 224, 82, 94))) g.FillRectangle(tint, track.X, track.Y, zone, track.Height);
            }
            foreach (double tick in new double[] { 0, 7, 14, 21, max })
            {
                if (tick > max) continue;
                int x = track.X + (int)(track.Width * tick / max);
                using (var pen = new Pen(Theme.Frost)) g.DrawLine(pen, x, track.Y, x, track.Bottom);
                string text = tick == 0 ? "Today" : tick == max ? max.ToString("0") + " days" : tick.ToString("0");
                Painter.DrawText(g, text, F.R(7.5f), Theme.StormBlue, new Rectangle(x - 30, track.Bottom + 4, 60, 16), StringAlignment.Center, StringAlignment.Center);
            }

            for (int i = 0; i < count; i++)
            {
                int y = track.Y + i * rowH;
                double days = i < Values.Length ? Math.Min(Math.Max(Values[i], 0), max) : 0;
                int width = Math.Max((int)(track.Width * days / max), 6);

                Painter.DrawText(g, Labels[i], F.M(9f), Theme.InkBlue, new Rectangle(area.X, y, nameW - 8, rowH), StringAlignment.Near, StringAlignment.Center);
                Painter.FillRounded(g, new Rectangle(track.X, y + rowH / 2 - 7, width, 14), 5, ColorAt(i), Color.Empty);
                string right = i < RightTexts.Length ? RightTexts[i] : "";
                Painter.DrawText(g, right, F.R(8.5f), Theme.StormBlue, new Rectangle(track.Right + 8, y, rightW - 8, rowH), StringAlignment.Near, StringAlignment.Center);
            }
        }

        private void DrawRows(Graphics g, Rectangle area)
        {
            int rowH = BarsInRows ? 44 : 38;
            int count = Math.Min(Labels.Length, Math.Max(area.Height / rowH, 1));
            double max = BarMax > 0 ? BarMax : (Values.Length > 0 ? Values.Max() : 0);

            for (int i = 0; i < count; i++)
            {
                int y = area.Y + i * rowH;
                Painter.DrawText(g, Labels[i], F.M(9.5f), Theme.InkBlue, new Rectangle(area.X, y, area.Width - 150, 22), StringAlignment.Near, StringAlignment.Center);
                string right = i < RightTexts.Length ? RightTexts[i] : "";
                Painter.DrawText(g, right, F.R(9f), Theme.StormBlue, new Rectangle(area.Right - 150, y, 150, 22), StringAlignment.Far, StringAlignment.Center);

                if (BarsInRows && i < Values.Length)
                {
                    Painter.FillRounded(g, new Rectangle(area.X, y + 26, area.Width, 6), 3, Theme.Frost, Color.Empty);
                    int width = max <= 0 || Values[i] <= 0 ? 0 : Math.Max((int)(area.Width * Values[i] / max), 6);
                    if (width > 0) Painter.FillRounded(g, new Rectangle(area.X, y + 26, width, 6), 3, ColorAt(i), Color.Empty);
                }
                else if (i < count - 1)
                {
                    using (var pen = new Pen(Theme.Frost)) g.DrawLine(pen, area.X, y + rowH - 6, area.Right, y + rowH - 6);
                }
            }
        }
    }
}