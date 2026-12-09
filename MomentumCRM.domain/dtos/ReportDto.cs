using System.Collections.Generic;

namespace MomentumCRM.domain.dtos
{
    // A finished report as plain text, so the screen can show it in a table and save it as CSV
    public class ReportDto
    {
        public string Title { get; set; } = string.Empty;

        public string Subtitle { get; set; } = string.Empty;       // the date range and branch

        public List<string> Columns { get; set; } = new List<string>();

        public List<List<string>> Rows { get; set; } = new List<List<string>>();

        public string Summary { get; set; } = string.Empty;        // the totals line

        public List<string> Insights { get; set; } = new List<string>();   // short plain sentences about the data
    }
}