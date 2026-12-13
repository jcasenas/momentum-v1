using System.Collections.Generic;

namespace MomentumCRM.Models
{
    // A finished report as text, built on the screen from entity lists (never sent anywhere)
    public class ReportTable
    {
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public List<string> Columns { get; set; } = new List<string>();
        public List<List<string>> Rows { get; set; } = new List<List<string>>();
        public string Summary { get; set; }
        public List<string> Insights { get; set; } = new List<string>();
    }
}