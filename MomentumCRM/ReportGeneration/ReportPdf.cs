using MomentumCRM.Models;
using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MomentumCRM.Helpers
{
    // Turns a report into a PDF (A4 landscape): the agency name, the report and its dates at the top, key figures,
    // one labelled table for each section (cells wrap so nothing is cut off), then the insights and suggested follow-up.
    // Every page has the page number at the bottom right; "Prepared by" and the date it was made are on the last page only.
    // Uses the PdfSharp NuGet package.
    public static class ReportPdf
    {
        private const double PageWidth = 841.89;      // A4 landscape, in points
        private const double PageHeight = 595.28;
        private const double Margin = 36;
        private const double LineHeight = 10.5;       // one line of table text
        private const double CellPad = 6;             // above and below the text in a row
        private const double HeaderHeight = 22;
        private const int MaxLines = 4;               // longer text is shortened with "..."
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
            XFont section = new XFont("Arial", 11, XFontStyle.Bold);
            XFont tileLabel = new XFont("Arial", 7.5, XFontStyle.Regular);
            XFont tileValue = new XFont("Arial", 15, XFontStyle.Bold);

            XColor navy = XColor.FromArgb(14, 28, 67);
            XColor ink = XColor.FromArgb(10, 18, 44);
            XColor gray = XColor.FromArgb(104, 117, 156);
            XColor blue = XColor.FromArgb(48, 92, 222);
            XColor band = XColor.FromArgb(244, 246, 252);
            XColor line = XColor.FromArgb(226, 231, 245);

            var document = new PdfDocument();
            document.Info.Title = report.Title;
            document.Info.Author = preparedBy ?? "Momentum";
            document.Info.Subject = companyName ?? "";

            double tableWidth = PageWidth - 2 * Margin;

            // The window's flat table is one section when the report has no sections of its own
            var sections = report.Sections != null && report.Sections.Count > 0
                ? report.Sections
                : new List<ReportSection> { new ReportSection { Columns = report.Columns, Rows = report.Rows } };

            PdfPage page = null;
            XGraphics gfx = null;
            double y = 0;

            // starts a page; the first one carries the heading, later ones a small "continued" line
            Action<bool> newPage = first =>
            {
                if (gfx != null) gfx.Dispose();
                page = document.AddPage();
                page.Size = PageSize.A4;
                page.Orientation = PageOrientation.Landscape;
                gfx = XGraphics.FromPdfPage(page);

                y = Margin;
                if (first)
                {
                    gfx.DrawString(companyName ?? "", agency, new XSolidBrush(ink), new XRect(Margin, y, tableWidth, 28), XStringFormats.Center);
                    gfx.DrawString(report.Title ?? "", title, new XSolidBrush(blue), new XRect(Margin, y + 32, tableWidth, 18), XStringFormats.Center);
                    gfx.DrawString(report.Subtitle ?? "", small, new XSolidBrush(gray), new XRect(Margin, y + 52, tableWidth, 12), XStringFormats.Center);
                    gfx.DrawLine(new XPen(line, 1), Margin, y + 74, PageWidth - Margin, y + 74);
                    y += 90;
                }
                else
                {
                    gfx.DrawString((companyName ?? "") + " - " + report.Title + " (continued)", small, new XSolidBrush(gray),
                                   new XRect(Margin, y, tableWidth, 12), XStringFormats.CenterLeft);
                    y += 22;
                }
            };

            // moves to a new page when less than this much room is left
            Action<double> ensure = needed =>
            {
                if (y + needed > ContentBottom) newPage(false);
            };

            Action<string[], double[], bool[]> tableHeader = (columns, widths, right) =>
            {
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

            // a titled list of short paragraphs (the insights, the suggested follow-up)
            Action<string, List<string>> bullets = (heading, items) =>
            {
                if (items == null) return;
                var shown = items.Where(i => !string.IsNullOrWhiteSpace(i)).Take(8).ToList();
                if (shown.Count == 0) return;

                double textWidth = tableWidth - 16;
                var wrapped = shown.Select(n => Wrap(gfx, n, small, textWidth, 4)).ToList();
                double needed = 40 + wrapped.Sum(w => w.Count * 12 + 4);

                y += 12;
                ensure(needed);

                gfx.DrawString(heading, section, new XSolidBrush(ink), new XRect(Margin, y, tableWidth, 16), XStringFormats.CenterLeft);
                y += 24;
                foreach (List<string> note in wrapped)
                {
                    gfx.DrawEllipse(new XSolidBrush(blue), Margin + 2, y + 4, 4, 4);
                    for (int k = 0; k < note.Count; k++)
                        gfx.DrawString(note[k], small, new XSolidBrush(ink), new XRect(Margin + 14, y + k * 12, textWidth, 12), XStringFormats.CenterLeft);
                    y += note.Count * 12 + 4;
                }
            };

            newPage(true);

            // key figures: up to four tiles side by side
            if (report.Highlights != null && report.Highlights.Count > 0)
            {
                int n = Math.Min(report.Highlights.Count, 4);
                double gap = 12;
                double w = (tableWidth - gap * (n - 1)) / n;
                double h = 48;
                for (int i = 0; i < n; i++)
                {
                    double x = Margin + i * (w + gap);
                    gfx.DrawRectangle(new XSolidBrush(band), new XRect(x, y, w, h));
                    gfx.DrawRectangle(new XSolidBrush(blue), new XRect(x, y, 3, h));
                    gfx.DrawString(Fit(gfx, report.Highlights[i].Key.ToUpper(), tileLabel, w - 24), tileLabel, new XSolidBrush(gray),
                                   new XRect(x + 14, y + 7, w - 20, 12), XStringFormats.CenterLeft);
                    gfx.DrawString(Fit(gfx, report.Highlights[i].Value ?? "", tileValue, w - 24), tileValue, new XSolidBrush(ink),
                                   new XRect(x + 14, y + 21, w - 20, 22), XStringFormats.CenterLeft);
                }
                y += h + 22;
            }

            // the tables
            foreach (ReportSection part in sections)
            {
                string[] columns = part.Columns.ToArray();
                bool[] right = columns.Select(c => IsNumeric(c)).ToArray();

                // the heading stays with the start of its table
                ensure(string.IsNullOrEmpty(part.Heading) ? 70 : 96);
                if (!string.IsNullOrEmpty(part.Heading))
                {
                    gfx.DrawString(part.Heading, section, new XSolidBrush(ink), new XRect(Margin, y, tableWidth, 16), XStringFormats.CenterLeft);
                    y += 22;
                }

                if (part.Rows.Count == 0)
                {
                    gfx.DrawString("None in this period.", small, new XSolidBrush(gray), new XRect(Margin + 6, y, 400, 20), XStringFormats.CenterLeft);
                    y += 34;
                    continue;
                }

                double[] widths = ColumnWidths(gfx, columns, part.Rows, body, head, tableWidth);
                tableHeader(columns, widths, right);

                for (int r = 0; r < part.Rows.Count; r++)
                {
                    // wrap every cell, the tallest one sets the row height
                    var cells = new List<string>[widths.Length];
                    int lines = 1;
                    for (int c = 0; c < widths.Length; c++)
                    {
                        string text = c < part.Rows[r].Count ? part.Rows[r][c] : "";
                        cells[c] = Wrap(gfx, text, body, widths[c] - 14, MaxLines);
                        lines = Math.Max(lines, cells[c].Count);
                    }
                    double height = lines * LineHeight + 2 * CellPad;

                    if (y + height > ContentBottom)
                    {
                        newPage(false);
                        tableHeader(columns, widths, right);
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

                // what the table adds up to
                if (!string.IsNullOrWhiteSpace(part.Footnote))
                {
                    var note = Wrap(gfx, part.Footnote, bold, tableWidth - 12, 2);
                    ensure(note.Count * 12 + 12);
                    y += 8;
                    for (int k = 0; k < note.Count; k++)
                        gfx.DrawString(note[k], bold, new XSolidBrush(ink), new XRect(Margin + 6, y + k * 12, tableWidth - 12, 12), XStringFormats.CenterLeft);
                    y += note.Count * 12;
                }
                y += 26;
            }

            bullets("Insights", report.Insights);
            bullets("Suggested follow-up", report.Actions);

            if (gfx != null) gfx.Dispose();

            // footer on every page, drawn last so the page count is known.
            // Only the last page says who prepared the report and when.
            int total = document.PageCount;
            for (int p = 0; p < total; p++)
            {
                using (XGraphics g = XGraphics.FromPdfPage(document.Pages[p], XGraphicsPdfPageOptions.Append))
                {
                    g.DrawLine(new XPen(line, 0.5), Margin, FooterTop - 6, PageWidth - Margin, FooterTop - 6);

                    if (p == total - 1)
                    {
                        g.DrawString("Prepared by", small, new XSolidBrush(gray), new XRect(Margin, FooterTop, 300, 11), XStringFormats.CenterLeft);
                        g.DrawString(preparedBy ?? "", bold, new XSolidBrush(ink), new XRect(Margin, FooterTop + 12, 300, 12), XStringFormats.CenterLeft);
                        g.DrawString("Generated on", small, new XSolidBrush(gray), new XRect(Margin + 260, FooterTop, 300, 11), XStringFormats.CenterLeft);
                        g.DrawString(DateTime.Now.ToString("MMMM d, yyyy h:mm tt"), bold, new XSolidBrush(ink), new XRect(Margin + 260, FooterTop + 12, 300, 12), XStringFormats.CenterLeft);
                    }
                    else
                    {
                        g.DrawString((companyName ?? "") + "  |  " + report.Title, small, new XSolidBrush(gray), new XRect(Margin, FooterTop + 12, 500, 12), XStringFormats.CenterLeft);
                    }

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
            return c.Contains("(php)") || c.Contains("amount") || c.Contains("days left") || c.Contains("rating");
        }

        // Each column starts at the width of its widest text (first 300 rows, at most 190 points), never narrower than its heading,
        // then all are stretched or squeezed to the page. Long text wraps in its cell instead of being cut.
        private static double[] ColumnWidths(XGraphics gfx, string[] columns, List<List<string>> rows, XFont body, XFont head, double available)
        {
            int n = columns.Length;
            var widths = new double[n];
            var minimum = new double[n];
            for (int c = 0; c < n; c++)
            {
                double header = gfx.MeasureString(columns[c].ToUpper(), head).Width + 16;
                double w = header;
                foreach (var row in rows.Take(300))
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