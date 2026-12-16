using System.Collections.Generic;

namespace MomentumCRM.Models
{
    // One table of a report (for example one month of payments, or the inquiries of a period)
    public class ReportSection
    {
        public string Heading { get; set; }
        public List<string> Columns { get; set; } = new List<string>();
        public List<List<string>> Rows { get; set; } = new List<List<string>>();
        public string Footnote { get; set; }
    }

    // A finished report as text, built on the screen from entity lists (never sent anywhere).
    // Columns and Rows are the one flat table shown in the window. Sections are the same rows split into the tables the PDF prints.
    public class ReportTable
    {
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public List<string> Columns { get; set; } = new List<string>();
        public List<List<string>> Rows { get; set; } = new List<List<string>>();
        public string Summary { get; set; }

        // The key figures printed as tiles at the top of the PDF (label, value)
        public List<KeyValuePair<string, string>> Highlights { get; set; } = new List<KeyValuePair<string, string>>();

        public List<ReportSection> Sections { get; set; } = new List<ReportSection>();

        // What the data shows, and what to do about it
        public List<string> Insights { get; set; } = new List<string>();
        public List<string> Actions { get; set; } = new List<string>();
    }
}