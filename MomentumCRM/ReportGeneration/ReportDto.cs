using System.Collections.Generic;

namespace MomentumCRM.Models
{
    // A finished report as text
    public class ReportDto
    {
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public List<string> Columns { get; set; }
        public List<List<string>> Rows { get; set; }
        public string Summary { get; set; }
        public List<string> Insights { get; set; }
    }
}