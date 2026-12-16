using System.Collections.Generic;
using System.Linq;
using MomentumCRM.domain.entities;

namespace MomentumCRM.domain.rules
{
    // Validation for a line of the report export history. The API runs it before saving.
    public static class ReportExportRules
    {
        public static readonly string[] Kinds = { "payments", "interactions", "production", "contracts", "requests", "customers", "retention" };

        public static List<string> Validate(ReportExport x)
        {
            var errors = new List<string>();

            if (!Kinds.Contains((x.Kind ?? "").Trim().ToLowerInvariant()))
                errors.Add("Unknown report.");

            if (string.IsNullOrWhiteSpace(x.Title) || x.Title.Trim().Length > 100)
                errors.Add("The report title is required (100 characters or less).");

            if (string.IsNullOrWhiteSpace(x.FileName) || x.FileName.Trim().Length > 200)
                errors.Add("The file name is required (200 characters or less).");

            if (x.FilePath != null && x.FilePath.Length > 500)
                errors.Add("The file path is too long.");

            if (x.RowCount < 0)
                errors.Add("The number of rows can't be negative.");

            if (x.DateFrom.HasValue && x.DateTo.HasValue && x.DateTo.Value.Date < x.DateFrom.Value.Date)
                errors.Add("The end date can't be before the start date.");

            return errors;
        }
    }
}