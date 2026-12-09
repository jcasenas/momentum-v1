using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.services
{
    // The agency's plan and the terms and conditions. Plans and terms live in the Master database.
    public class SubscriptionService
    {
        private readonly MasterCrmDbContext _master;
        private readonly TenantCrmDbContext _tenant;
        private readonly UserSession _session;

        public SubscriptionService(MasterCrmDbContext master, TenantCrmDbContext tenant, UserSession session)
        {
            _master = master;
            _tenant = tenant;
            _session = session;
        }

        // =============== subscription ===============
        public SubscriptionDto GetSubscription()
        {
            var subscriptions = _master.CompanySubscriptions
                .AsNoTracking()
                .Include(s => s.Plan)
                .Where(s => s.CompanyId == _session.CompanyId)
                .OrderByDescending(s => s.StartDate)
                .ToList();

            var dto = new SubscriptionDto
            {
                History = subscriptions.Select(s => new SubscriptionHistoryDto
                {
                    PlanName = s.Plan?.Name ?? "",
                    MonthlyFee = s.Plan?.MonthlyFee ?? 0,
                    MaxUsers = s.Plan?.MaxUsers ?? 0,
                    MaxBranches = s.Plan?.MaxBranches ?? 0,
                    StartDate = s.StartDate,
                    EndDate = s.EndDate,
                    Status = s.Status.ToString()
                }).ToList()
            };

            var current = subscriptions.FirstOrDefault();
            if (current?.Plan == null) return dto;

            dto.HasSubscription = true;
            dto.PlanName = current.Plan.Name;
            dto.MonthlyFee = current.Plan.MonthlyFee;
            dto.MaxUsers = current.Plan.MaxUsers;
            dto.MaxBranches = current.Plan.MaxBranches;
            dto.StartDate = current.StartDate;
            dto.EndDate = current.EndDate;
            dto.DaysLeft = (current.EndDate.Date - DateTime.Today).Days;
            dto.Status = current.Status.ToString();
            dto.UsersUsed = new EmployeeRepository(_tenant).CountActive();
            dto.BranchesUsed = _tenant.Branches.Count(b => b.IsActive);
            return dto;
        }

        // =============== terms and conditions ===============
        private TermsVersion? Latest()
        {
            return _master.TermsVersions.AsNoTracking().OrderByDescending(t => t.Version).FirstOrDefault();
        }

        public TermsDto? LatestTerms()
        {
            var latest = Latest();
            if (latest == null) return null;

            return new TermsDto
            {
                Version = latest.Version,
                Title = latest.Title,
                Body = latest.Body,
                PublishedAt = latest.PublishedAt,
                AcceptedByMe = _master.TermsAcceptances.Any(a => a.IdentityUserId == _session.IdentityUserId
                                                              && a.TermsVersionId == latest.TermsVersionId)
            };
        }

        // The logged-in user accepts the latest version (once)
        public void Accept()
        {
            var latest = Latest();
            if (latest == null) return;

            bool already = _master.TermsAcceptances.Any(a => a.IdentityUserId == _session.IdentityUserId
                                                          && a.TermsVersionId == latest.TermsVersionId);
            if (already) return;

            _master.TermsAcceptances.Add(new TermsAcceptance
            {
                IdentityUserId = _session.IdentityUserId,
                TermsVersionId = latest.TermsVersionId
            });
            _master.SaveChanges();
        }

        // For the Admin: the latest terms and who in the agency has accepted which version
        public TermsReportDto? Report()
        {
            var latest = Latest();
            if (latest == null) return null;

            var employees = new EmployeeRepository(_tenant).GetAll();
            var ids = employees.Select(e => e.IdentityUserId).ToList();

            var names = _master.Users
                .AsNoTracking()
                .Where(u => ids.Contains(u.Id))
                .Select(u => new { u.Id, u.UserName })
                .ToList()
                .ToDictionary(u => u.Id, u => u.UserName ?? "");

            // The newest version each person accepted
            var accepted = _master.TermsAcceptances
                .AsNoTracking()
                .Include(a => a.TermsVersion)
                .Where(a => ids.Contains(a.IdentityUserId))
                .ToList()
                .GroupBy(a => a.IdentityUserId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(a => a.TermsVersion!.Version).First());

            var people = employees.Select(e =>
            {
                accepted.TryGetValue(e.IdentityUserId, out var a);
                return new TermsAcceptanceDto
                {
                    EmployeeId = e.EmployeeId,
                    FullName = e.FullName,
                    Username = names.TryGetValue(e.IdentityUserId, out var name) ? name : "",
                    Role = e.Role.ToString(),
                    AcceptedVersion = a?.TermsVersion?.Version,
                    AcceptedAt = a?.AcceptedAt
                };
            }).ToList();

            return new TermsReportDto
            {
                Version = latest.Version,
                Title = latest.Title,
                Body = latest.Body,
                PublishedAt = latest.PublishedAt,
                People = people
            };
        }
    }
}