using MomentumCRM.Models;
using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MomentumCRM.Helpers
{
    // Turns a report into a PDF (A4 landscape): the agency name, the report and its dates at the top,
    // a labelled table whose cells wrap so nothing is cut off, a few plain insights, and
    // "Prepared by" at the bottom left with the page number at the right. Uses the PdfSharp NuGet package.
    public static class ReportPdf
    {
        private const double PageWidth = 841.89;      // A4 landscape, in points
        private const double PageHeight = 595.28;
        private const double Margin = 36;
        private const double LineHeight = 10.5;       // one line of table text
        private const double CellPad = 6;             // above and below the text in a row
        private const double HeaderHeight = 22;
        private const int MaxLines = 3;               // longer text is shortened with "..."
        private const double FooterTop = PageHeight - Margin - 24;
        private const double ContentBottom = FooterTop - 10;

        public static void Save(ReportTable report, string companyName, string preparedBy, string path)
        {
            XFont body = new XFont("Arial", 8, XFontStyle.Regular);
            XFont head = new XFont("Arial", 7.5, XFontStyle.Bold);
            XFont small = new XFont("Arial", 8.5, XFontStyle.Regular);
            XFont bold = new XFont("Arial", 9.5, XFontStyle.Bold);
            XFont agency = new XFont("Arial", 22, XFontStyle.Bold);
            XFont title = new XFont("Arial", 14, XFontStyle.Bold);
            XFont caption = new XFont("Arial", 9, XFontStyle.Bold);

            XColor navy = XColor.FromArgb(14, 28, 67);
            XColor ink = XColor.FromArgb(10, 18, 44);
            XColor gray = XColor.FromArgb(104, 117, 156);
            XColor blue = XColor.FromArgb(48, 92, 222);
            XColor band = XColor.FromArgb(244, 246, 252);
            XColor line = XColor.FromArgb(226, 231, 245);

            var document = new PdfDocument();
            document.Info.Title = report.Title;
            document.Info.Author = preparedBy ?? "Momentum";

            double tableWidth = PageWidth - 2 * Margin;
            string[] columns = report.Columns.ToArray();
            bool[] right = columns.Select(c => IsNumeric(c)).ToArray();
            string tableLabel = "Table: " + report.Title + " (" + report.Rows.Count + (report.Rows.Count == 1 ? " record)" : " records)");

            PdfPage page = null;
            XGraphics gfx = null;
            double y = 0;
            double[] widths = null;

            // starts a page; the first one carries the heading, later ones a small "continued" line
            Action<bool> newPage = first =>
            {
                if (gfx != null) gfx.Dispose();
                page = document.AddPage();
                page.Size = PageSize.A4;
                page.Orientation = PageOrientation.Landscape;
                gfx = XGraphics.FromPdfPage(page);
                if (widths == null) widths = ColumnWidths(gfx, report, body, head, tableWidth);

                y = Margin;
                if (first)
                {
                    gfx.DrawString(companyName ?? "", agency, new XSolidBrush(ink), new XRect(Margin, y, tableWidth, 28), XStringFormats.Center);
                    gfx.DrawString(report.Title, title, new XSolidBrush(blue), new XRect(Margin, y + 32, tableWidth, 18), XStringFormats.Center);
                    gfx.DrawString(report.Subtitle ?? "", small, new XSolidBrush(gray), new XRect(Margin, y + 52, tableWidth, 12), XStringFormats.Center);
                    gfx.DrawLine(new XPen(line, 1), Margin, y + 74, PageWidth - Margin, y + 74);
                    y += 88;
                }
                else
                {
                    gfx.DrawString((companyName ?? "") + " - " + report.Title + " (continued)", small, new XSolidBrush(gray),
                                   new XRect(Margin, y, tableWidth, 12), XStringFormats.CenterLeft);
                    y += 22;
                }
            };

            Action tableHeader = () =>
            {
                gfx.DrawString(tableLabel, caption, new XSolidBrush(ink), new XRect(Margin, y, tableWidth, 14), XStringFormats.CenterLeft);
                y += 18;

                gfx.DrawRectangle(new XSolidBrush(navy), new XRect(Margin, y, tableWidth, HeaderHeight));
                double x = Margin;
                for (int c = 0; c < widths.Length; c++)
                {
                    gfx.DrawString(Fit(gfx, columns[c].ToUpper(), head, widths[c] - 10), head, new XSolidBrush(XColor.FromArgb(193, 206, 245)),
                                   new XRect(x + 6, y, widths[c] - 12, HeaderHeight), right[c] ? XStringFormats.CenterRight : XStringFormats.CenterLeft);
                    x += widths[c];
                }
                y += HeaderHeight;
            };

            newPage(true);
            tableHeader();

            if (report.Rows.Count == 0)
            {
                gfx.DrawString("No records in this period.", small, new XSolidBrush(gray), new XRect(Margin + 6, y, 400, 26), XStringFormats.CenterLeft);
                y += 26;
            }

            for (int r = 0; r < report.Rows.Count; r++)
            {
                // wrap every cell, the tallest one sets the row height
                var cells = new List<string>[widths.Length];
                int lines = 1;
                for (int c = 0; c < widths.Length; c++)
                {
                    string text = c < report.Rows[r].Count ? report.Rows[r][c] : "";
                    cells[c] = Wrap(gfx, text, body, widths[c] - 14, MaxLines);
                    lines = Math.Max(lines, cells[c].Count);
                }
                double height = lines * LineHeight + 2 * CellPad;

                if (y + height > ContentBottom)
                {
                    newPage(false);
                    tableHeader();
                }

                if (r % 2 == 1) gfx.DrawRectangle(new XSolidBrush(band), new XRect(Margin, y, tableWidth, height));

                double x = Margin;
                for (int c = 0; c < widths.Length; c++)
                {
                    for (int k = 0; k < cells[c].Count; k++)
                        gfx.DrawString(cells[c][k], body, new XSolidBrush(ink),
                                       new XRect(x + 6, y + CellPad + k * LineHeight, widths[c] - 12, LineHeight),
                                       right[c] ? XStringFormats.CenterRight : XStringFormats.CenterLeft);
                    x += widths[c];
                }
                gfx.DrawLine(new XPen(line, 0.5), Margin, y + height, PageWidth - Margin, y + height);
                y += height;
            }

            // insights: the totals line first, then what the data suggests
            var notes = new List<string>();
            if (!string.IsNullOrWhiteSpace(report.Summary)) notes.Add(report.Summary);
            if (report.Insights != null) notes.AddRange(report.Insights.Where(i => !string.IsNullOrWhiteSpace(i)));

            if (notes.Count > 0)
            {
                double textWidth = tableWidth - 16;
                var wrapped = notes.Select(n => Wrap(gfx, n, small, textWidth, 4)).ToList();
                double needed = 30 + wrapped.Sum(w => w.Count * 12 + 4);

                y += 18;
                if (y + needed > ContentBottom)
                {
                    newPage(false);
                }

                gfx.DrawString("Insights", caption, new XSolidBrush(ink), new XRect(Margin, y, tableWidth, 14), XStringFormats.CenterLeft);
                y += 20;
                foreach (List<string> note in wrapped)
                {
                    gfx.DrawEllipse(new XSolidBrush(blue), Margin + 2, y + 4, 4, 4);
                    for (int k = 0; k < note.Count; k++)
                        gfx.DrawString(note[k], small, new XSolidBrush(ink), new XRect(Margin + 14, y + k * 12, textWidth, 12), XStringFormats.CenterLeft);
                    y += note.Count * 12 + 4;
                }
            }

            if (gfx != null) gfx.Dispose();

            // footer on every page, drawn last so the page count is known
            int total = document.PageCount;
            for (int p = 0; p < total; p++)
            {
                using (XGraphics g = XGraphics.FromPdfPage(document.Pages[p], XGraphicsPdfPageOptions.Append))
                {
                    g.DrawLine(new XPen(line, 0.5), Margin, FooterTop - 6, PageWidth - Margin, FooterTop - 6);
                    g.DrawString("Prepared by", small, new XSolidBrush(gray), new XRect(Margin, FooterTop, 300, 11), XStringFormats.CenterLeft);
                    g.DrawString(preparedBy ?? "", bold, new XSolidBrush(ink), new XRect(Margin, FooterTop + 12, 300, 12), XStringFormats.CenterLeft);
                    g.DrawString("Page " + (p + 1) + " of " + total, small, new XSolidBrush(gray),
                                 new XRect(PageWidth - Margin - 200, FooterTop + 12, 200, 12), XStringFormats.CenterRight);
                }
            }

            document.Save(path);
            document.Close();
        }

        // Amounts, counts and day numbers read better against the right edge
        private static bool IsNumeric(string column)
        {
            string c = (column ?? "").ToLower();
            return c.Contains("amount") || c.Contains("days left") || c.Contains("rating");
        }

        // Each column starts at the width of its widest text (first 300 rows, at most 190 points), never narrower than its heading,
        // then all are stretched or squeezed to the page. Long text wraps in its cell instead of being cut.
        private static double[] ColumnWidths(XGraphics gfx, ReportTable report, XFont body, XFont head, double available)
        {
            int n = report.Columns.Count;
            var widths = new double[n];
            var minimum = new double[n];
            for (int c = 0; c < n; c++)
            {
                double header = gfx.MeasureString(report.Columns[c].ToUpper(), head).Width + 16;
                double w = header;
                foreach (var row in report.Rows.Take(300))
                    if (c < row.Count) w = Math.Max(w, gfx.MeasureString(row[c] ?? "", body).Width + 16);
                minimum[c] = header;
                widths[c] = Math.Min(w, Math.Max(190, header));
            }

            double total = widths.Sum();
            if (total <= available)
            {
                for (int c = 0; c < n; c++) widths[c] = widths[c] * available / total;
                return widths;
            }

            // too wide: take the difference from the columns that have room above their heading width
            double shrink = total - available;
            double room = Enumerable.Range(0, n).Sum(c => widths[c] - minimum[c]);
            if (room >= shrink)
            {
                for (int c = 0; c < n; c++) widths[c] -= (widths[c] - minimum[c]) * shrink / room;
            }
            else
            {
                for (int c = 0; c < n; c++) widths[c] = minimum[c] * available / minimum.Sum();
            }
            return widths;
        }

        // Breaks text into lines that fit the width (long words are split). Past maxLines the last line ends with "...".
        private static List<string> Wrap(XGraphics gfx, string text, XFont font, double width, int maxLines)
        {
            var lines = new List<string>();
            if (string.IsNullOrEmpty(text)) { lines.Add(""); return lines; }

            string current = "";
            foreach (string word in text.Replace("\r", " ").Replace("\n", " ").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string piece = word;
                while (gfx.MeasureString(piece, font).Width > width && piece.Length > 1)
                {
                    // a single word wider than the cell: put as much of it as fits on its own line
                    int take = piece.Length - 1;
                    while (take > 1 && gfx.MeasureString(piece.Substring(0, take), font).Width > width) take--;
                    if (current.Length > 0) { lines.Add(current); current = ""; }
                    lines.Add(piece.Substring(0, take));
                    piece = piece.Substring(take);
                }

                string attempt = current.Length == 0 ? piece : current + " " + piece;
                if (gfx.MeasureString(attempt, font).Width <= width) current = attempt;
                else
                {
                    if (current.Length > 0) lines.Add(current);
                    current = piece;
                }
            }
            if (current.Length > 0) lines.Add(current);
            if (lines.Count == 0) lines.Add("");

            if (lines.Count > maxLines)
            {
                lines = lines.Take(maxLines).ToList();
                string last = lines[maxLines - 1];
                while (last.Length > 1 && gfx.MeasureString(last + "...", font).Width > width)
                    last = last.Substring(0, last.Length - 1);
                lines[maxLines - 1] = last.TrimEnd() + "...";
            }
            return lines;
        }

        // Cuts text that is too wide and ends it with "..."
        private static string Fit(XGraphics gfx, string text, XFont font, double width)
        {
            if (string.IsNullOrEmpty(text)) return "";
            if (gfx.MeasureString(text, font).Width <= width) return text;

            string cut = text;
            while (cut.Length > 1 && gfx.MeasureString(cut + "...", font).Width > width)
                cut = cut.Substring(0, cut.Length - 1);
            return cut + "...";
        }
    }
}