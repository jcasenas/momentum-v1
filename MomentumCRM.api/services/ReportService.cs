using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.services
{
    // Builds the reports from the same repositories the screens use.
    // Admin can pick a branch (or all); a Manager only ever gets their own branch.
    public class ReportService
    {
        public static readonly string[] Kinds = { "payments", "interactions", "production", "contracts", "requests", "customers" };

        private readonly UserSession _session;
        private readonly TenantCrmDbContext _ctx;

        public ReportService(TenantCrmDbContext ctx, UserSession session)
        {
            _ctx = ctx;
            _session = session;
        }

        public ReportDto? Build(string kind, DateTime from, DateTime to, int? requestedBranchId)
        {
            int? branch = _session.Role == Role.Admin ? requestedBranchId : _session.BranchId;
            from = from.Date;
            to = to.Date;

            ReportDto? report;
            switch (kind.ToLower())
            {
                case "payments": report = Payments(from, to, branch); break;
                case "interactions": report = Interactions(from, to, branch); break;
                case "production": report = Production(from, to, branch); break;
                case "contracts": report = Contracts(from, to, branch); break;
                case "requests": report = Requests(from, to, branch); break;
                case "customers": report = Customers(branch); break;   // the Dashboard's "Customers by status" table (no date range)
                default: return null;
            }

            report.Subtitle = from.ToString("MMM d, yyyy") + " to " + to.ToString("MMM d, yyyy");
            return report;
        }

        private static bool InRange(DateTime date, DateTime from, DateTime to)
        {
            return date.Date >= from && date.Date <= to;
        }

        // Times are saved in UTC; reports show local dates
        private static DateTime Local(DateTime utc)
        {
            return DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime();
        }

        private static string Day(DateTime d)
        {
            return d.ToString("yyyy-MM-dd");
        }

        private static string Money(decimal amount)
        {
            return amount.ToString("N2");
        }

        // "InEditing" -> "In Editing"
        private static string Spaced(string value)
        {
            return Regex.Replace(value, "(?<!^)([A-Z])", " $1");
        }

        private static string Short(string? text, int length)
        {
            string one = (text ?? "").Replace("\r", " ").Replace("\n", " ");
            return one.Length > length ? one.Substring(0, length) + "..." : one;
        }

        private static string Pct(int part, int whole)
        {
            return whole <= 0 ? "0%" : (part * 100.0 / whole).ToString("0") + "%";
        }

        // The most common non-empty value and how many times it appears
        private static (string Name, int Count) MostCommon(IEnumerable<string?> values)
        {
            var top = values.Where(v => !string.IsNullOrWhiteSpace(v))
                            .GroupBy(v => v!)
                            .Select(g => (Name: g.Key, Count: g.Count()))
                            .OrderByDescending(x => x.Count)
                            .FirstOrDefault();
            return top;
        }

        // ---------- payments received (by the date they were paid) ----------
        private ReportDto Payments(DateTime from, DateTime to, int? branch)
        {
            var rows = new PaymentRepository(_ctx).GetPayments(branch)
                .Where(p => InRange(p.PaidDate, from, to))
                .OrderBy(p => p.PaidDate)
                .ToList();

            var paid = rows.Where(p => p.Status == PaymentStatus.Paid).ToList();
            return new ReportDto
            {
                Title = "Payments received",
                Columns = new List<string> { "Month", "Customer", "Tier", "Amount (PHP)", "Paid date", "Recorded by", "Status", "Void details" },
                Rows = rows.Select(p => new List<string>
                {
                    p.ForMonth.ToString("yyyy-MM"),
                    p.Retainer?.Customer?.Name ?? "",
                    p.Retainer?.Tier?.Name ?? "",
                    Money(p.Amount),
                    Day(p.PaidDate),
                    p.RecordedBy?.FullName ?? "",
                    p.Status.ToString(),
                    p.Status == PaymentStatus.Voided
                        ? "Voided by " + (p.VoidedBy?.FullName ?? "unknown") + (string.IsNullOrWhiteSpace(p.VoidReason) ? "" : ": " + p.VoidReason)
                        : ""
                }).ToList(),
                Summary = paid.Count + " payments received, total PHP " + Money(paid.Sum(p => p.Amount))
                        + (rows.Count > paid.Count ? " (" + (rows.Count - paid.Count) + " voided not counted)" : ""),
                Insights = PaymentInsights(rows, paid)
            };
        }

        private static List<string> PaymentInsights(List<domain.entities.Payment> rows, List<domain.entities.Payment> paid)
        {
            var list = new List<string>();
            if (paid.Count == 0)
            {
                list.Add("No payments were received in this period.");
                return list;
            }

            decimal total = paid.Sum(p => p.Amount);
            var largest = paid.OrderByDescending(p => p.Amount).First();
            list.Add("The average payment is PHP " + Money(total / paid.Count) + ". The largest is PHP " + Money(largest.Amount)
                     + " from " + (largest.Retainer?.Customer?.Name ?? "a customer") + ".");

            var byCustomer = paid.GroupBy(p => p.Retainer?.Customer?.Name ?? "Unknown")
                                 .Select(g => new { Name = g.Key, Sum = g.Sum(p => p.Amount) })
                                 .OrderByDescending(x => x.Sum).First();
            list.Add(byCustomer.Name + " paid the most: PHP " + Money(byCustomer.Sum) + " (" + (total == 0 ? "0" : (byCustomer.Sum * 100 / total).ToString("0")) + "% of the total).");

            var byMonth = paid.GroupBy(p => p.ForMonth.ToString("MMMM yyyy"))
                              .Select(g => new { Month = g.Key, Sum = g.Sum(p => p.Amount) })
                              .OrderByDescending(x => x.Sum).First();
            list.Add("Most was collected for " + byMonth.Month + ": PHP " + Money(byMonth.Sum) + ".");

            int voided = rows.Count - paid.Count;
            if (voided > 0) list.Add(voided + (voided == 1 ? " payment was voided" : " payments were voided") + " and is not counted in the total.");
            return list;
        }

        // ---------- inquiries, complaints and feedback (by the date they were logged) ----------
        private ReportDto Interactions(DateTime from, DateTime to, int? branch)
        {
            var repo = new InteractionRepository(_ctx);
            var all = new List<(string Type, domain.entities.CustomerInteraction Item)>();
            foreach (InteractionKind kind in Enum.GetValues<InteractionKind>())
                foreach (var i in repo.GetAll(kind, branch))
                    all.Add((kind.ToString(), i));

            var rows = all.Where(x => InRange(Local(x.Item.DateLogged), from, to)).OrderBy(x => x.Item.DateLogged).ToList();
            int open = rows.Count(x => x.Item.Status != InteractionStatus.Resolved);

            return new ReportDto
            {
                Title = "Customer interactions",
                Columns = new List<string> { "Date", "Type", "Customer", "Subject", "Rating", "Status", "Logged by", "Resolved by" },
                Rows = rows.Select(x => new List<string>
                {
                    Day(Local(x.Item.DateLogged)),
                    x.Type,
                    x.Item.Customer?.Name ?? "",
                    x.Item.Subject,
                    x.Item.Rating?.ToString() ?? "",
                    Spaced(x.Item.Status.ToString()),
                    x.Item.LoggedBy?.FullName ?? "",
                    x.Item.ResolvedBy?.FullName ?? ""
                }).ToList(),
                Summary = rows.Count + " interactions: " + rows.Count(x => x.Type == "Inquiry") + " inquiries, "
                        + rows.Count(x => x.Type == "Complaint") + " complaints, " + rows.Count(x => x.Type == "Feedback")
                        + " feedback. " + open + " not resolved yet.",
                Insights = InteractionInsights(rows.Select(x => (x.Type, x.Item)).ToList(), open)
            };
        }

        private static List<string> InteractionInsights(List<(string Type, domain.entities.CustomerInteraction Item)> rows, int open)
        {
            var list = new List<string>();
            if (rows.Count == 0)
            {
                list.Add("Nothing was logged in this period.");
                return list;
            }

            int complaints = rows.Count(x => x.Type == "Complaint");
            list.Add("Complaints make up " + Pct(complaints, rows.Count) + " of the " + rows.Count + " entries.");
            list.Add(open == 0 ? "Everything logged in this period has been resolved."
                               : open + " of " + rows.Count + " (" + Pct(open, rows.Count) + ") are not resolved yet.");

            var rated = rows.Where(x => x.Item.Rating.HasValue).ToList();
            if (rated.Count > 0)
                list.Add("The average rating is " + rated.Average(x => (double)x.Item.Rating!.Value).ToString("0.0") + " from " + rated.Count + " rated "
                         + (rated.Count == 1 ? "entry." : "entries."));

            var top = MostCommon(rows.Select(x => x.Item.Customer?.Name));
            if (top.Count > 1) list.Add(top.Name + " logged the most: " + top.Count + " entries.");
            return list;
        }

        // ---------- production (by the date the deliverable was created) ----------
        private ReportDto Production(DateTime from, DateTime to, int? branch)
        {
            var rows = new ProductionRepository(_ctx).GetAll(branch, null)
                .Where(d => InRange(Local(d.CreatedAt), from, to))
                .OrderBy(d => d.CreatedAt)
                .ToList();

            return new ReportDto
            {
                Title = "Production output",
                Columns = new List<string> { "Created", "Customer", "Platforms", "Title", "Videographer", "Editor", "Caption writer", "Status", "Posting date" },
                Rows = rows.Select(d => new List<string>
                {
                    Day(Local(d.CreatedAt)),
                    d.ContentRequest?.Customer?.Name ?? "",
                    string.Join(", ", d.Platforms.OrderBy(p => p.Platform).Select(p => p.Platform.ToString())),
                    d.Title ?? "",
                    d.Videographer?.FullName ?? "",
                    d.Editor?.FullName ?? "",
                    d.SocialMediaManager?.FullName ?? "",
                    Spaced(d.Status.ToString()),
                    d.Platforms.Any(p => p.PostAt != null) ? Day(d.Platforms.Where(p => p.PostAt != null).Min(p => p.PostAt!.Value)) : ""
                }).ToList(),
                Summary = rows.Count + " deliverables, " + rows.Count(d => d.Status == DeliverableStatus.Scheduled) + " scheduled, "
                        + rows.Count(d => d.Status != DeliverableStatus.Scheduled) + " still in production",
                Insights = ProductionInsights(rows)
            };
        }

        private static List<string> ProductionInsights(List<domain.entities.Deliverable> rows)
        {
            var list = new List<string>();
            if (rows.Count == 0)
            {
                list.Add("No deliverables were created in this period.");
                return list;
            }

            var platform = MostCommon(rows.SelectMany(d => d.Platforms.Select(p => p.Platform.ToString())));
            if (platform.Count > 0)
                list.Add(platform.Name + " is the most used platform: " + platform.Count + " of " + rows.Count + " deliverables (" + Pct(platform.Count, rows.Count) + ").");

            int multi = rows.Count(d => d.Platforms.Count > 1);
            if (multi > 0) list.Add(multi + " of " + rows.Count + " (" + Pct(multi, rows.Count) + ") are posted on more than one platform.");

            int scheduled = rows.Count(d => d.Status == DeliverableStatus.Scheduled);
            list.Add(scheduled + " of " + rows.Count + " (" + Pct(scheduled, rows.Count) + ") are scheduled for posting.");

            var waiting = MostCommon(rows.Where(d => d.Status != DeliverableStatus.Scheduled).Select(d => Spaced(d.Status.ToString())));
            if (waiting.Count > 0) list.Add("Most unfinished work is at " + waiting.Name + " (" + waiting.Count + ").");

            var people = rows.SelectMany(d => new[] { d.Videographer?.FullName, d.Editor?.FullName, d.SocialMediaManager?.FullName });
            var busiest = MostCommon(people);
            if (busiest.Count > 1) list.Add(busiest.Name + " is on the most deliverables: " + busiest.Count + ".");
            return list;
        }

        // ---------- Active contracts ending in the range (the range is the expiry date) ----------
        private ReportDto Contracts(DateTime from, DateTime to, int? branch)
        {
            DateTime today = DateTime.Today;
            var rows = new AgreementRepository(_ctx).GetContracts(branch)
                .Where(c => c.Status == ContractStatus.Active && InRange(c.ExpiryDate, from, to))
                .OrderBy(c => c.ExpiryDate)
                .ToList();

            return new ReportDto
            {
                Title = "Contracts expiring",
                Columns = new List<string> { "Customer", "Version", "Signed", "Expires", "Days left", "Status" },
                Rows = rows.Select(c => new List<string>
                {
                    c.Customer?.Name ?? "",
                    "v" + c.Version,
                    Day(c.SignedDate),
                    Day(c.ExpiryDate),
                    (c.ExpiryDate.Date - today).Days.ToString(),
                    c.Status.ToString()
                }).ToList(),
                Summary = rows.Count + " active contracts end in this period",
                Insights = ContractInsights(rows, today)
            };
        }

        private static List<string> ContractInsights(List<domain.entities.Contract> rows, DateTime today)
        {
            var list = new List<string>();
            if (rows.Count == 0)
            {
                list.Add("No active contract ends in this period.");
                return list;
            }

            var first = rows[0];
            int days = (first.ExpiryDate.Date - today).Days;
            list.Add("The first to end is " + (first.Customer?.Name ?? "a customer") + " on " + Day(first.ExpiryDate) + " ("
                     + (days <= 0 ? "today or already past" : days == 1 ? "in 1 day" : "in " + days + " days") + ").");

            int soon = rows.Count(c => (c.ExpiryDate.Date - today).Days <= 7);
            list.Add(soon > 0 ? soon + (soon == 1 ? " contract ends" : " contracts end") + " within 7 days and needs a renewal conversation now."
                              : "None ends within 7 days, so there is time to prepare renewals.");
            return list;
        }

        // ---------- every customer, grouped by status (behind the Dashboard's Customers by status chart) ----------
        private ReportDto Customers(int? branch)
        {
            var query = _ctx.Customers.AsNoTracking().Include(c => c.Branch).Include(c => c.Manager).AsQueryable();
            if (branch != null) query = query.Where(c => c.BranchId == branch);

            var rows = query.OrderBy(c => c.Status).ThenBy(c => c.Name).ToList();
            var byStatus = rows.GroupBy(c => c.Status.ToString()).Select(g => g.Key + " " + g.Count()).ToList();

            return new ReportDto
            {
                Title = "Customers",
                Columns = new List<string> { "Customer", "Status", "Content type", "Branch", "Manager", "Email", "Added" },
                Rows = rows.Select(c => new List<string>
                {
                    c.Name,
                    c.Status.ToString(),
                    Spaced(c.ContentType.ToString()),
                    c.Branch?.Name ?? "",
                    c.Manager?.FullName ?? "",
                    c.Email ?? "",
                    Day(c.DateAdded)
                }).ToList(),
                Summary = rows.Count + " customers" + (byStatus.Count > 0 ? ": " + string.Join(", ", byStatus) : ""),
                Insights = new List<string>()
            };
        }

        // ---------- content requests (by the date they were made) ----------
        private ReportDto Requests(DateTime from, DateTime to, int? branch)
        {
            var rows = new ContentRequestRepository(_ctx).GetAll(branch)
                .Where(r => InRange(Local(r.CreatedAt), from, to))
                .OrderBy(r => r.CreatedAt)
                .ToList();

            return new ReportDto
            {
                Title = "Content requests",
                Columns = new List<string> { "Created", "Customer", "Brief", "Due date", "Requested by", "Status", "Reviewed by" },
                Rows = rows.Select(r => new List<string>
                {
                    Day(Local(r.CreatedAt)),
                    r.Customer?.Name ?? "",
                    Short(r.Brief, 80),
                    r.DueDate.HasValue ? Day(r.DueDate.Value) : "",
                    r.RequestedBy?.FullName ?? "",
                    r.Status.ToString(),
                    r.ReviewedBy?.FullName ?? ""
                }).ToList(),
                Summary = rows.Count + " requests: " + rows.Count(r => r.Status == ContentRequestStatus.Approved) + " approved, "
                        + rows.Count(r => r.Status == ContentRequestStatus.Pending) + " pending, "
                        + rows.Count(r => r.Status == ContentRequestStatus.Rejected) + " rejected",
                Insights = RequestInsights(rows.Select(r => (r.Status, r.Customer?.Name)).ToList())
            };
        }

        private static List<string> RequestInsights(List<(ContentRequestStatus Status, string? Customer)> rows)
        {
            var list = new List<string>();
            if (rows.Count == 0)
            {
                list.Add("No content requests were made in this period.");
                return list;
            }

            int approved = rows.Count(r => r.Status == ContentRequestStatus.Approved);
            int rejected = rows.Count(r => r.Status == ContentRequestStatus.Rejected);
            int pending = rows.Count(r => r.Status == ContentRequestStatus.Pending);
            if (approved + rejected > 0)
                list.Add(Pct(approved, approved + rejected) + " of the reviewed requests were approved (" + approved + " of " + (approved + rejected) + ").");
            if (pending > 0) list.Add(pending + (pending == 1 ? " request is" : " requests are") + " still waiting for review.");

            var customer = MostCommon(rows.Select(r => r.Customer));
            if (customer.Count > 1) list.Add(customer.Name + " made the most requests: " + customer.Count + ".");
            return list;
        }
    }
}