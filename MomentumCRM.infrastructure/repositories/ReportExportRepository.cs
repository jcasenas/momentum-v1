using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.entities;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.infrastructure.repositories
{
    // The report export history of one tenant database. Rows are only added, never changed or deleted.
    public class ReportExportRepository
    {
        private readonly TenantCrmDbContext _ctx;

        public ReportExportRepository(TenantCrmDbContext ctx)
        {
            _ctx = ctx;
        }

        // Newest first. exportedById null = everyone's (Admin); a number = only that person's (Manager).
        public List<ReportExport> GetRecent(int? exportedById, int take)
        {
            IQueryable<ReportExport> query = _ctx.ReportExports.AsNoTracking().Include(e => e.ExportedBy);
            if (exportedById != null) query = query.Where(e => e.ExportedById == exportedById);
            return query.OrderByDescending(e => e.ExportedAt).Take(take).ToList();
        }

        public int Add(ReportExport x)
        {
            _ctx.ReportExports.Add(x);
            _ctx.SaveChanges();
            return x.ReportExportId;
        }
    }
}