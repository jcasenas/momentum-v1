using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Helpers
{
    // Drawing shared by the custom controls and the grid cells
    public static class Painter
    {
        public static void Prepare(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        }

        public static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(r);
                return path;
            }

            int d = radius * 2;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void FillRounded(Graphics g, Rectangle r, int radius, Color fill, Color border)
        {
            using (GraphicsPath path = RoundedRect(r, radius))
            {
                using (var brush = new SolidBrush(fill)) g.FillPath(brush, path);
                if (!border.IsEmpty)
                    using (var pen = new Pen(border)) g.DrawPath(pen, path);
            }
        }

        public static void DrawText(Graphics g, string text, Font font, Color color, Rectangle bounds,
                                    StringAlignment horizontal, StringAlignment vertical)
        {
            using (var format = new StringFormat())
            {
                format.Alignment = horizontal;
                format.LineAlignment = vertical;
                format.Trimming = StringTrimming.EllipsisCharacter;
                format.FormatFlags = StringFormatFlags.NoWrap;
                using (var brush = new SolidBrush(color))
                    g.DrawString(text ?? "", font, brush, bounds, format);
            }
        }

        public static void DrawButton(Graphics g, Rectangle r, string text, ButtonKind kind, bool hover, bool enabled, Font font)
        {
            Color fill, border, fore;
            if (!enabled)
            {
                fill = Theme.Frost; border = Color.Empty; fore = Theme.LightPeriwinkle;
            }
            else if (kind == ButtonKind.Primary)
            {
                fill = hover ? Theme.Azure : Theme.Base; border = Color.Empty; fore = Color.White;
            }
            else if (kind == ButtonKind.Danger)
            {
                fill = hover ? Theme.RedTint : Color.White; border = Theme.RedBorder; fore = Theme.RedText;
            }
            else
            {
                fill = hover ? Theme.Frost : Color.White; border = Theme.Base; fore = Theme.Base;
            }

            FillRounded(g, r, 8, fill, border);
            DrawText(g, text, font, fore, r, StringAlignment.Center, StringAlignment.Center);
        }

        // Pill with a tinted background, like the status badges in the design
        public static void DrawBadge(Graphics g, Rectangle cell, string text, Color back, Color fore)
        {
            Font font = F.B(9f);
            int textWidth;
            using (var format = StringFormat.GenericTypographic)
                textWidth = (int)Math.Ceiling(g.MeasureString(text, font, 400, format).Width);

            var pill = new Rectangle(cell.X + 16, cell.Y + (cell.Height - 24) / 2, textWidth + 26, 24);
            FillRounded(g, pill, 12, back, Color.Empty);
            DrawText(g, text, font, fore, pill, StringAlignment.Center, StringAlignment.Center);
        }

        private static readonly Color[] AvatarBack =
        {
            ColorTranslator.FromHtml("#FADADF"), ColorTranslator.FromHtml("#E4DDF9"), ColorTranslator.FromHtml("#D8EEDF"),
            ColorTranslator.FromHtml("#FBE6D3"), ColorTranslator.FromHtml("#DCE4FA")
        };

        private static readonly Color[] AvatarFore =
        {
            ColorTranslator.FromHtml("#C2415A"), ColorTranslator.FromHtml("#6B4FC2"), ColorTranslator.FromHtml("#2E7D4F"),
            ColorTranslator.FromHtml("#C26A1D"), ColorTranslator.FromHtml("#305CDE")
        };

        // Circle with initials. The color comes from the name, so a customer always gets the same one.
        public static void DrawAvatar(Graphics g, Rectangle bounds, string name)
        {
            int sum = 0;
            foreach (char c in name ?? "") sum += c;
            int i = sum % AvatarBack.Length;

            using (var brush = new SolidBrush(AvatarBack[i])) g.FillEllipse(brush, bounds);
            DrawText(g, Initials(name), F.B(9f), AvatarFore[i], bounds, StringAlignment.Center, StringAlignment.Center);
        }

        public static string Initials(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "?";
            string[] parts = name.Trim().Split(' ');
            string first = parts[0].Substring(0, 1);
            string last = parts.Length > 1 ? parts[parts.Length - 1].Substring(0, 1) : "";
            return (first + last).ToUpper();
        }

        // Active = green, Prospect = blue, Paused = amber, Churned = red
        public static void CustomerStatusColors(string status, out Color back, out Color fore)
        {
            if (status == "Active") { back = Theme.GreenTint; fore = Theme.GreenText; }
            else if (status == "Prospect") { back = Theme.BlueTint; fore = Theme.Base; }
            else if (status == "Paused") { back = Theme.AmberTint; fore = Theme.AmberText; }
            else { back = Theme.RedTint; fore = Theme.RedText; }
        }

        // Active = green, Paused = amber, Cancelled / Terminated = red, anything else (Expired, Inactive) = gray
        public static void SimpleStatusColors(string status, out Color back, out Color fore)
        {
            if (status == "Active") { back = Theme.GreenTint; fore = Theme.GreenText; }
            else if (status == "Paused") { back = Theme.AmberTint; fore = Theme.AmberText; }
            else if (status == "Cancelled" || status == "Terminated") { back = Theme.RedTint; fore = Theme.RedText; }
            else { back = Theme.Frost; fore = Theme.StormBlue; }
        }

        // The on/off switch (blue when on, gray when off)
        public static void DrawToggle(Graphics g, Rectangle bounds, bool on)
        {
            FillRounded(g, bounds, bounds.Height / 2, on ? Theme.Base : Theme.IceBlue, Color.Empty);
            int knob = bounds.Height - 6;
            int x = on ? bounds.Right - knob - 3 : bounds.X + 3;
            using (var brush = new SolidBrush(Color.White))
                g.FillEllipse(brush, x, bounds.Y + 3, knob, knob);
        }

        // Small rounded square with a symbol, like the "%" tile in the promotion library
        public static void DrawTile(Graphics g, Rectangle bounds, string symbol)
        {
            FillRounded(g, bounds, 8, Theme.Frost, Color.Empty);
            DrawText(g, symbol, F.B(10f), Theme.Base, bounds, StringAlignment.Center, StringAlignment.Center);
        }

        // The production steps: gray at the start, then blue, amber, violet, green as work moves on
        public static void DeliverableStatusColors(string status, out Color back, out Color fore)
        {
            if (status == "Filmed") { back = Theme.BlueTint; fore = Theme.Base; }
            else if (status == "InEditing") { back = Theme.AmberTint; fore = Theme.AmberText; }
            else if (status == "ForApproval" || status == "CaptionReview")
            {
                back = ColorTranslator.FromHtml("#E4DDF9"); fore = ColorTranslator.FromHtml("#6B4FC2");
            }
            else if (status == "Approved" || status == "Scheduled") { back = Theme.GreenTint; fore = Theme.GreenText; }
            else { back = Theme.Frost; fore = Theme.StormBlue; }
        }

        // Paid = green, Pending = amber, Voided = gray
        public static void PaymentStatusColors(string status, out Color back, out Color fore)
        {
            if (status == "Paid") { back = Theme.GreenTint; fore = Theme.GreenText; }
            else if (status == "Pending") { back = Theme.AmberTint; fore = Theme.AmberText; }
            else { back = Theme.Frost; fore = Theme.StormBlue; }
        }

        // Amounts are shown as PHP 30,000.00 (the peso sign is missing from some fonts)
        public static string Money(decimal amount)
        {
            return "PHP " + amount.ToString("N2");
        }

        // Open = needs a reply (amber), InProgress = being handled (blue), Resolved = done (green)
        public static void StatusColors(string apiStatus, out Color back, out Color fore)
        {
            if (apiStatus == "Resolved") { back = Theme.GreenTint; fore = Theme.GreenText; }
            else if (apiStatus == "InProgress") { back = Theme.BlueTint; fore = Theme.Base; }
            else { back = Theme.AmberTint; fore = Theme.AmberText; }
        }
    }
}