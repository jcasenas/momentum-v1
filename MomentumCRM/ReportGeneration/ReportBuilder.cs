using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.Models;

namespace MomentumCRM.Helpers
{
    // Turns the entity lists the Reports API returns into the table, totals line and insights of each report.
    // The API already filtered them to the period and the branch; this only decides how they read.
    public static class ReportBuilder
    {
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
            return Regex.Replace(value ?? "", "(?<!^)([A-Z])", " $1");
        }

        private static string Short(string text, int length)
        {
            string one = (text ?? "").Replace("\r", " ").Replace("\n", " ");
            return one.Length > length ? one.Substring(0, length) + "..." : one;
        }

        private static string Pct(int part, int whole)
        {
            return whole <= 0 ? "0%" : (part * 100.0 / whole).ToString("0") + "%";
        }

        // The most common non-empty value and how many times it appears (Key null, Value 0 when there is none)
        private static KeyValuePair<string, int> MostCommon(IEnumerable<string> values)
        {
            return values.Where(v => !string.IsNullOrWhiteSpace(v))
                         .GroupBy(v => v)
                         .Select(g => new KeyValuePair<string, int>(g.Key, g.Count()))
                         .OrderByDescending(x => x.Value)
                         .FirstOrDefault();
        }

        // ---------- payments received ----------
        public static ReportTable Payments(List<Payment> rows)
        {
            var paid = rows.Where(p => p.Status == PaymentStatus.Paid).ToList();
            return new ReportTable
            {
                Title = "Payments received",
                Columns = new List<string> { "Month", "Customer", "Tier", "Amount (PHP)", "Paid date", "Recorded by", "Status", "Void details" },
                Rows = rows.Select(p => new List<string>
                {
                    p.ForMonth.ToString("yyyy-MM"),
                    p.CustomerName ?? "",
                    p.TierName ?? "",
                    Money(p.Amount),
                    Day(p.PaidDate),
                    p.RecordedByName ?? "",
                    p.Status.ToString(),
                    p.Status == PaymentStatus.Voided
                        ? "Voided by " + (p.VoidedByName ?? "unknown") + (string.IsNullOrWhiteSpace(p.VoidReason) ? "" : ": " + p.VoidReason)
                        : ""
                }).ToList(),
                Summary = paid.Count + " payments received, total PHP " + Money(paid.Sum(p => p.Amount))
                        + (rows.Count > paid.Count ? " (" + (rows.Count - paid.Count) + " voided not counted)" : ""),
                Insights = PaymentInsights(rows, paid)
            };
        }

        private static List<string> PaymentInsights(List<Payment> rows, List<Payment> paid)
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
                     + " from " + (largest.CustomerName ?? "a customer") + ".");

            var byCustomer = paid.GroupBy(p => p.CustomerName ?? "Unknown")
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

        // ---------- inquiries, complaints and feedback ----------
        // A complaint is Feedback with a Negative sentiment
        private static string KindOf(CustomerInteraction i)
        {
            if (i.Type.ToString() == "Inquiry") return "Inquiry";
            return i.Sentiment.ToString() == "Negative" ? "Complaint" : "Feedback";
        }

        public static ReportTable Interactions(List<CustomerInteraction> rows)
        {
            int open = rows.Count(i => i.Status != InteractionStatus.Resolved);

            return new ReportTable
            {
                Title = "Customer interactions",
                Columns = new List<string> { "Date", "Type", "Customer", "Subject", "Rating", "Status", "Logged by", "Resolved by" },
                Rows = rows.Select(i => new List<string>
                {
                    Day(Local(i.DateLogged)),
                    KindOf(i),
                    i.CustomerName ?? "",
                    i.Subject,
                    i.Rating.HasValue ? i.Rating.Value.ToString() : "",
                    Spaced(i.Status.ToString()),
                    i.LoggedByName ?? "",
                    i.ResolvedByName ?? ""
                }).ToList(),
                Summary = rows.Count + " interactions: " + rows.Count(i => KindOf(i) == "Inquiry") + " inquiries, "
                        + rows.Count(i => KindOf(i) == "Complaint") + " complaints, " + rows.Count(i => KindOf(i) == "Feedback")
                        + " feedback. " + open + " not resolved yet.",
                Insights = InteractionInsights(rows, open)
            };
        }

        private static List<string> InteractionInsights(List<CustomerInteraction> rows, int open)
        {
            var list = new List<string>();
            if (rows.Count == 0)
            {
                list.Add("Nothing was logged in this period.");
                return list;
            }

            int complaints = rows.Count(i => KindOf(i) == "Complaint");
            list.Add("Complaints make up " + Pct(complaints, rows.Count) + " of the " + rows.Count + " entries.");
            list.Add(open == 0 ? "Everything logged in this period has been resolved."
                               : open + " of " + rows.Count + " (" + Pct(open, rows.Count) + ") are not resolved yet.");

            var rated = rows.Where(i => i.Rating.HasValue).ToList();
            if (rated.Count > 0)
                list.Add("The average rating is " + rated.Average(i => (double)i.Rating.Value).ToString("0.0") + " from " + rated.Count + " rated "
                         + (rated.Count == 1 ? "entry." : "entries."));

            var top = MostCommon(rows.Select(i => i.CustomerName));
            if (top.Value > 1) list.Add(top.Key + " logged the most: " + top.Value + " entries.");
            return list;
        }

        // ---------- production ----------
        public static ReportTable Production(List<Deliverable> rows)
        {
            return new ReportTable
            {
                Title = "Production output",
                Columns = new List<string> { "Created", "Customer", "Platforms", "Title", "Videographer", "Editor", "Caption writer", "Status", "Posting date" },
                Rows = rows.Select(d => new List<string>
                {
                    Day(Local(d.CreatedAt)),
                    d.CustomerName ?? "",
                    string.Join(", ", d.Platforms.OrderBy(p => p.Platform).Select(p => p.Platform.ToString())),
                    d.Title ?? "",
                    d.VideographerName ?? "",
                    d.EditorName ?? "",
                    d.SocialMediaManagerName ?? "",
                    Spaced(d.Status.ToString()),
                    d.Platforms.Any(p => p.PostAt != null) ? Day(d.Platforms.Where(p => p.PostAt != null).Min(p => p.PostAt.Value)) : ""
                }).ToList(),
                Summary = rows.Count + " deliverables, " + rows.Count(d => d.Status == DeliverableStatus.Scheduled) + " scheduled, "
                        + rows.Count(d => d.Status != DeliverableStatus.Scheduled) + " still in production",
                Insights = ProductionInsights(rows)
            };
        }

        private static List<string> ProductionInsights(List<Deliverable> rows)
        {
            var list = new List<string>();
            if (rows.Count == 0)
            {
                list.Add("No deliverables were created in this period.");
                return list;
            }

            var platform = MostCommon(rows.SelectMany(d => d.Platforms.Select(p => p.Platform.ToString())));
            if (platform.Value > 0)
                list.Add(platform.Key + " is the most used platform: " + platform.Value + " of " + rows.Count + " deliverables (" + Pct(platform.Value, rows.Count) + ").");

            int multi = rows.Count(d => d.Platforms.Count > 1);
            if (multi > 0) list.Add(multi + " of " + rows.Count + " (" + Pct(multi, rows.Count) + ") are posted on more than one platform.");

            int scheduled = rows.Count(d => d.Status == DeliverableStatus.Scheduled);
            list.Add(scheduled + " of " + rows.Count + " (" + Pct(scheduled, rows.Count) + ") are scheduled for posting.");

            var waiting = MostCommon(rows.Where(d => d.Status != DeliverableStatus.Scheduled).Select(d => Spaced(d.Status.ToString())));
            if (waiting.Value > 0) list.Add("Most unfinished work is at " + waiting.Key + " (" + waiting.Value + ").");

            var people = rows.SelectMany(d => new[] { d.VideographerName, d.EditorName, d.SocialMediaManagerName });
            var busiest = MostCommon(people);
            if (busiest.Value > 1) list.Add(busiest.Key + " is on the most deliverables: " + busiest.Value + ".");
            return list;
        }

        // ---------- Active contracts ending in the period ----------
        public static ReportTable Contracts(List<Contract> rows)
        {
            DateTime today = DateTime.Today;
            return new ReportTable
            {
                Title = "Contracts expiring",
                Columns = new List<string> { "Customer", "Version", "Signed", "Expires", "Days left", "Status" },
                Rows = rows.Select(c => new List<string>
                {
                    c.CustomerName ?? "",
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

        private static List<string> ContractInsights(List<Contract> rows, DateTime today)
        {
            var list = new List<string>();
            if (rows.Count == 0)
            {
                list.Add("No active contract ends in this period.");
                return list;
            }

            var first = rows[0];
            int days = (first.ExpiryDate.Date - today).Days;
            list.Add("The first to end is " + (first.CustomerName ?? "a customer") + " on " + Day(first.ExpiryDate) + " ("
                     + (days <= 0 ? "today or already past" : days == 1 ? "in 1 day" : "in " + days + " days") + ").");

            int soon = rows.Count(c => (c.ExpiryDate.Date - today).Days <= 7);
            list.Add(soon > 0 ? soon + (soon == 1 ? " contract ends" : " contracts end") + " within 7 days and needs a renewal conversation now."
                              : "None ends within 7 days, so there is time to prepare renewals.");
            return list;
        }

        // ---------- every customer, grouped by status ----------
        public static ReportTable Customers(List<Customer> rows)
        {
            var byStatus = rows.GroupBy(c => c.Status.ToString()).Select(g => g.Key + " " + g.Count()).ToList();
            return new ReportTable
            {
                Title = "Customers",
                Columns = new List<string> { "Customer", "Status", "Content type", "Branch", "Manager", "Email", "Added" },
                Rows = rows.Select(c => new List<string>
                {
                    c.Name,
                    c.Status.ToString(),
                    Spaced(c.ContentType.ToString()),
                    c.BranchName ?? "",
                    c.ManagerName ?? "",
                    c.Email ?? "",
                    Day(c.DateAdded)
                }).ToList(),
                Summary = rows.Count + " customers" + (byStatus.Count > 0 ? ": " + string.Join(", ", byStatus) : ""),
                Insights = new List<string>()
            };
        }

        // ---------- content requests ----------
        public static ReportTable Requests(List<ContentRequest> rows)
        {
            return new ReportTable
            {
                Title = "Content requests",
                Columns = new List<string> { "Created", "Customer", "Brief", "Due date", "Requested by", "Status", "Reviewed by" },
                Rows = rows.Select(r => new List<string>
                {
                    Day(Local(r.CreatedAt)),
                    r.CustomerName ?? "",
                    Short(r.Brief, 80),
                    r.DueDate.HasValue ? Day(r.DueDate.Value) : "",
                    r.RequestedByName ?? "",
                    r.Status.ToString(),
                    r.ReviewedByName ?? ""
                }).ToList(),
                Summary = rows.Count + " requests: " + rows.Count(r => r.Status == ContentRequestStatus.Approved) + " approved, "
                        + rows.Count(r => r.Status == ContentRequestStatus.Pending) + " pending, "
                        + rows.Count(r => r.Status == ContentRequestStatus.Rejected) + " rejected",
                Insights = RequestInsights(rows)
            };
        }

        private static List<string> RequestInsights(List<ContentRequest> rows)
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

            var customer = MostCommon(rows.Select(r => r.CustomerName));
            if (customer.Value > 1) list.Add(customer.Key + " made the most requests: " + customer.Value + ".");
            return list;
        }
    }
}