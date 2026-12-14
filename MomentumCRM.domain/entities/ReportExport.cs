using System;
using System.Collections.Generic;
using System.Text;

namespace MomentumCRM.domain.entities
{
    // One line of the report export history: a report saved as a PDF, with the filters it was run with,
    // who saved it, when, and where the file went on that computer. Rows are only ever added.
    public class ReportExport : SyncEntity
    {
        public int ReportExportId { get; set; }

        // payments, interactions, production, contracts, requests or customers
        public string Kind { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public DateTime? DateFrom { get; set; }

        public DateTime? DateTo { get; set; }

        public int? BranchId { get; set; }

        public int RowCount { get; set; }

        public string FileName { get; set; } = string.Empty;

        // Where the PDF was saved on the computer that exported it
        public string? FilePath { get; set; }

        public int ExportedById { get; set; }

        public DateTime ExportedAt { get; set; } = DateTime.UtcNow;

        public Employee? ExportedBy { get; set; }

        // Screen-only field, filled in by the API. Not saved (ignored in TenantCrmDbContext).
        public string? ExportedByName { get; set; }
    }
}