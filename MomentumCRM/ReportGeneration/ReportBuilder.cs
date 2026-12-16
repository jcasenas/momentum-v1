using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.Models;

namespace MomentumCRM.Helpers
{
    // Turns the entity lists the Reports API returns into the tables, key figures and insights of each report.
    // The API already filtered them to the period, the branch and (for a Manager) the customers they handle;
    // this only decides how they read. Columns and Rows are the one table shown in the window,
    // Sections are the same rows split into the tables the PDF prints.
    public static class ReportBuilder
    {
        // ---------- small helpers ----------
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

        private static string Php(decimal amount)
        {
            return "PHP " + amount.ToString("N2");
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

        private static string Share(decimal part, decimal whole)
        {
            return whole <= 0 ? "0%" : (part * 100 / whole).ToString("0") + "%";
        }

        private static string Count(int n, string one, string many)
        {
            return n + " " + (n == 1 ? one : many);
        }

        private static string MonthName(DateTime d)
        {
            return d.ToString("MMMM yyyy");
        }

        private static DateTime FirstOfMonth(DateTime d)
        {
            return new DateTime(d.Year, d.Month, 1);
        }

        // "A", "A and B", "A, B and C"
        private static string Join(List<string> items)
        {
            if (items.Count == 0) return "";
            if (items.Count == 1) return items[0];
            return string.Join(", ", items.Take(items.Count - 1)) + " and " + items[items.Count - 1];
        }

        // Up to max names, then "and 3 more"
        private static string Names(IEnumerable<string> names, int max)
        {
            var list = names.Where(n => !string.IsNullOrWhiteSpace(n)).Distinct().ToList();
            if (list.Count <= max) return Join(list);
            return string.Join(", ", list.Take(max)) + " and " + (list.Count - max) + " more";
        }

        private static KeyValuePair<string, string> Tile(string label, string value)
        {
            return new KeyValuePair<string, string>(label, value);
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

        // ================= payments =================
        // One table per month the payments are for, with what was collected for that month
        public static ReportTable Payments(List<Payment> rows)
        {
            var paid = rows.Where(p => p.Status == PaymentStatus.Paid).ToList();
            var voided = rows.Where(p => p.Status == PaymentStatus.Voided).ToList();
            decimal total = paid.Sum(p => p.Amount);

            var sectionColumns = new List<string> { "Customer", "Tier", "Amount (PHP)", "Paid date", "Recorded by", "Status", "Void details" };
            var table = new ReportTable
            {
                Title = "Payments Report",
                Columns = new List<string> { "Month" }.Concat(sectionColumns).ToList(),
                Summary = paid.Count + " payments received, total PHP " + Money(total)
                        + (voided.Count > 0 ? " (" + voided.Count + " voided not counted)" : "")
            };

            foreach (var month in rows.GroupBy(p => FirstOfMonth(p.ForMonth)).OrderBy(g => g.Key))
            {
                var inMonth = month.OrderBy(p => p.PaidDate).ThenBy(p => p.CustomerName).ToList();
                var paidInMonth = inMonth.Where(p => p.Status == PaymentStatus.Paid).ToList();
                int voidedInMonth = inMonth.Count - paidInMonth.Count;

                var section = new ReportSection
                {
                    Heading = MonthName(month.Key),
                    Columns = sectionColumns,
                    Footnote = "Collected for " + MonthName(month.Key) + ": " + Php(paidInMonth.Sum(p => p.Amount)) + " from "
                             + Count(paidInMonth.Count, "payment", "payments")
                             + (voidedInMonth > 0 ? ". " + Count(voidedInMonth, "voided payment", "voided payments") + " not counted." : "")
                };

                foreach (var p in inMonth)
                {
                    var cells = new List<string>
                    {
                        p.CustomerName ?? "",
                        p.TierName ?? "",
                        Money(p.Amount),
                        Day(p.PaidDate),
                        p.RecordedByName ?? "",
                        p.Status.ToString(),
                        p.Status == PaymentStatus.Voided
                            ? "Voided by " + (p.VoidedByName ?? "unknown") + (string.IsNullOrWhiteSpace(p.VoidReason) ? "" : ": " + p.VoidReason)
                            : ""
                    };
                    section.Rows.Add(cells);
                    table.Rows.Add(new List<string> { month.Key.ToString("yyyy-MM") }.Concat(cells).ToList());
                }
                table.Sections.Add(section);
            }

            table.Highlights.Add(Tile("Total collected", Php(total)));
            table.Highlights.Add(Tile("Payments received", paid.Count.ToString()));
            table.Highlights.Add(Tile("Average payment", paid.Count == 0 ? "-" : Php(total / paid.Count)));
            table.Highlights.Add(Tile("Largest payment", paid.Count == 0 ? "-" : Php(paid.Max(p => p.Amount))));

            PaymentFindings(table, paid, voided);
            return table;
        }

        private static int DaysIntoMonth(Payment p)
        {
            return (p.PaidDate.Date - FirstOfMonth(p.ForMonth)).Days;
        }

        private static void PaymentFindings(ReportTable t, List<Payment> paid, List<Payment> voided)
        {
            if (paid.Count == 0)
            {
                t.Insights.Add("No payments were received in this period.");
            }
            else
            {
                decimal total = paid.Sum(p => p.Amount);

                // month against month
                var months = paid.GroupBy(p => FirstOfMonth(p.ForMonth))
                                 .Select(g => new { Month = g.Key, Sum = g.Sum(p => p.Amount) })
                                 .OrderBy(x => x.Month).ToList();
                if (months.Count >= 2)
                {
                    var best = months.OrderByDescending(x => x.Sum).First();
                    var low = months.OrderBy(x => x.Sum).First();
                    t.Insights.Add("Collections were highest for " + MonthName(best.Month) + " (" + Php(best.Sum) + ") and lowest for "
                                   + MonthName(low.Month) + " (" + Php(low.Sum) + ").");

                    var last = months[months.Count - 1];
                    var prev = months[months.Count - 2];
                    if (prev.Sum > 0)
                    {
                        double change = (double)((last.Sum - prev.Sum) * 100 / prev.Sum);
                        bool inProgress = last.Month == FirstOfMonth(DateTime.Today);
                        t.Insights.Add("Collections for " + MonthName(last.Month) + " are " + (change >= 0 ? "up " : "down ") + Math.Abs(change).ToString("0")
                                       + "% from " + MonthName(prev.Month) + (inProgress ? " (the month is not over yet)." : "."));
                    }
                }

                // who pays
                var byCustomer = paid.GroupBy(p => p.CustomerName ?? "Unknown")
                                     .Select(g => new { Name = g.Key, Sum = g.Sum(p => p.Amount) })
                                     .OrderByDescending(x => x.Sum).ToList();
                var top = byCustomer[0];
                string who = top.Name + " is the largest payer at " + Php(top.Sum) + " (" + Share(top.Sum, total) + " of collections)";
                if (byCustomer.Count >= 3) who += "; the top three customers account for " + Share(byCustomer.Take(3).Sum(x => x.Sum), total) + " of the total";
                t.Insights.Add(who + ".");

                // which tier
                var byTier = paid.GroupBy(p => string.IsNullOrWhiteSpace(p.TierName) ? "No tier" : p.TierName)
                                 .Select(g => new { Name = g.Key, Sum = g.Sum(p => p.Amount) })
                                 .OrderByDescending(x => x.Sum).ToList();
                if (byTier.Count > 1)
                    t.Insights.Add(byTier[0].Name + " retainers bring in the most: " + Php(byTier[0].Sum) + " (" + Share(byTier[0].Sum, total) + " of collections).");

                // how early they pay
                double average = paid.Average(p => DaysIntoMonth(p));
                var late = paid.Where(p => DaysIntoMonth(p) > 15).ToList();
                string timing = average >= 1
                    ? "Payments arrive " + average.ToString("0") + " days after the start of the month they cover, on average"
                    : "Payments usually arrive at or before the start of the month they cover";
                if (late.Count > 0) timing += "; " + late.Count + " (" + Pct(late.Count, paid.Count) + ") came in more than 15 days after it began";
                t.Insights.Add(timing + ".");

                if (byCustomer.Count > 1 && top.Sum * 100 / total >= 40)
                    t.Actions.Add(top.Name + " accounts for " + Share(top.Sum, total) + " of collections, so a delayed payment from them would noticeably affect cash flow.");
                if (late.Count > 0)
                    t.Actions.Add("Customers who paid late (" + Names(late.Select(p => p.CustomerName), 3) + ") may need an earlier reminder.");
            }

            if (voided.Count > 0)
            {
                t.Insights.Add(Count(voided.Count, "payment was", "payments were") + " voided (" + Php(voided.Sum(p => p.Amount)) + ") and "
                               + (voided.Count == 1 ? "is" : "are") + " not counted in the totals.");
                t.Actions.Add("Check the voided payments (" + Names(voided.Select(p => p.CustomerName), 3) + ") and record again any that were voided by mistake.");
            }
        }

        // ================= inquiries, complaints and feedback =================
        // A complaint is Feedback with a Negative sentiment
        private static string KindOf(CustomerInteraction i)
        {
            if (i.Type.ToString() == "Inquiry") return "Inquiry";
            return i.Sentiment.ToString() == "Negative" ? "Complaint" : "Feedback";
        }

        private static List<string> InteractionCells(CustomerInteraction i, bool withRating)
        {
            var cells = new List<string> { Day(Local(i.DateLogged)), i.CustomerName ?? "", i.Subject };
            if (withRating) cells.Add(i.Rating.HasValue ? i.Rating.Value.ToString() : "");
            cells.Add(Spaced(i.Status.ToString()));
            cells.Add(i.LoggedByName ?? "");
            cells.Add(i.ResolvedByName ?? "");
            return cells;
        }

        private static string RatingNote(List<CustomerInteraction> list)
        {
            var rated = list.Where(i => i.Rating.HasValue).ToList();
            return rated.Count == 0 ? "" : " Average rating " + rated.Average(i => (double)i.Rating.Value).ToString("0.0") + " from " + Count(rated.Count, "rating", "ratings") + ".";
        }

        // One table each for inquiries, complaints and feedback
        public static ReportTable Interactions(List<CustomerInteraction> rows)
        {
            var inquiries = rows.Where(i => KindOf(i) == "Inquiry").ToList();
            var complaints = rows.Where(i => KindOf(i) == "Complaint").ToList();
            var feedback = rows.Where(i => KindOf(i) == "Feedback").ToList();
            var unresolved = rows.Where(i => i.Status != InteractionStatus.Resolved).OrderBy(i => i.DateLogged).ToList();

            var table = new ReportTable
            {
                Title = "Customer Interactions Report",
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
                Summary = rows.Count + " interactions: " + inquiries.Count + " inquiries, " + complaints.Count + " complaints, " + feedback.Count
                        + " feedback. " + unresolved.Count + " not resolved yet."
            };

            var withoutRating = new List<string> { "Date", "Customer", "Subject", "Status", "Logged by", "Resolved by" };
            var withRating = new List<string> { "Date", "Customer", "Subject", "Rating", "Status", "Logged by", "Resolved by" };

            table.Sections.Add(new ReportSection
            {
                Heading = "Inquiries",
                Columns = withoutRating,
                Rows = inquiries.Select(i => InteractionCells(i, false)).ToList(),
                Footnote = Count(inquiries.Count, "inquiry", "inquiries") + ", " + inquiries.Count(i => i.Status != InteractionStatus.Resolved) + " not resolved yet."
            });
            table.Sections.Add(new ReportSection
            {
                Heading = "Complaints",
                Columns = withRating,
                Rows = complaints.Select(i => InteractionCells(i, true)).ToList(),
                Footnote = Count(complaints.Count, "complaint", "complaints") + ", " + complaints.Count(i => i.Status != InteractionStatus.Resolved) + " not resolved yet." + RatingNote(complaints)
            });
            table.Sections.Add(new ReportSection
            {
                Heading = "Feedback",
                Columns = withRating,
                Rows = feedback.Select(i => InteractionCells(i, true)).ToList(),
                Footnote = Count(feedback.Count, "positive feedback entry", "positive feedback entries") + "." + RatingNote(feedback)
            });

            var rated = rows.Where(i => i.Rating.HasValue).ToList();
            table.Highlights.Add(Tile("Interactions logged", rows.Count.ToString()));
            table.Highlights.Add(Tile("Complaints", complaints.Count.ToString()));
            table.Highlights.Add(Tile("Not resolved", unresolved.Count.ToString()));
            table.Highlights.Add(Tile("Average rating", rated.Count == 0 ? "-" : rated.Average(i => (double)i.Rating.Value).ToString("0.0") + " / 5"));

            InteractionFindings(table, rows, inquiries, complaints, feedback, unresolved);
            return table;
        }

        private static void InteractionFindings(ReportTable t, List<CustomerInteraction> rows, List<CustomerInteraction> inquiries,
                                                List<CustomerInteraction> complaints, List<CustomerInteraction> feedback, List<CustomerInteraction> unresolved)
        {
            if (rows.Count == 0)
            {
                t.Insights.Add("Nothing was logged in this period.");
                return;
            }

            t.Insights.Add(Pct(complaints.Count, rows.Count) + " of the " + rows.Count + " entries are complaints, " + Pct(inquiries.Count, rows.Count)
                           + " are inquiries and " + Pct(feedback.Count, rows.Count) + " are positive feedback.");

            int resolved = rows.Count - unresolved.Count;
            string resolution = resolved + " of " + rows.Count + " (" + Pct(resolved, rows.Count) + ") have been resolved.";
            if (unresolved.Count > 0)
            {
                var oldest = unresolved[0];
                int age = (DateTime.Today - Local(oldest.DateLogged).Date).Days;
                resolution += " The oldest open entry is " + Count(Math.Max(age, 0), "day", "days") + " old (" + (oldest.CustomerName ?? "a customer") + ": " + Short(oldest.Subject, 50) + ").";
            }
            t.Insights.Add(resolution);

            var complaintRatings = complaints.Where(i => i.Rating.HasValue).ToList();
            var feedbackRatings = feedback.Where(i => i.Rating.HasValue).ToList();
            if (complaintRatings.Count > 0 && feedbackRatings.Count > 0)
                t.Insights.Add("Positive feedback is rated " + feedbackRatings.Average(i => (double)i.Rating.Value).ToString("0.0")
                               + " on average, against " + complaintRatings.Average(i => (double)i.Rating.Value).ToString("0.0") + " on complaints.");

            var repeat = complaints.GroupBy(i => i.CustomerName ?? "Unknown")
                                   .Select(g => new { Name = g.Key, Count = g.Count() })
                                   .Where(x => x.Count >= 2).OrderByDescending(x => x.Count).ToList();
            if (repeat.Count > 0)
                t.Insights.Add(Join(repeat.Take(3).Select(x => x.Name + " (" + x.Count + ")").ToList()) + " logged more than one complaint in this period.");
            else
            {
                var busiest = MostCommon(rows.Select(i => i.CustomerName));
                if (busiest.Value > 1) t.Insights.Add(busiest.Key + " logged the most entries: " + busiest.Value + ".");
            }

            var openComplaints = complaints.Where(i => i.Status != InteractionStatus.Resolved).ToList();
            var openInquiries = inquiries.Where(i => i.Status != InteractionStatus.Resolved).ToList();
            if (openComplaints.Count > 0)
                t.Actions.Add("Follow up on " + Count(openComplaints.Count, "unresolved complaint", "unresolved complaints") + " from " + Names(openComplaints.Select(i => i.CustomerName), 3) + ".");
            if (openInquiries.Count > 0)
                t.Actions.Add("Respond to " + Count(openInquiries.Count, "open inquiry", "open inquiries") + " from " + Names(openInquiries.Select(i => i.CustomerName), 3) + ".");
            if (repeat.Count > 0)
                t.Actions.Add("Customers with repeated complaints (" + Names(repeat.Select(x => x.Name), 3) + ") may be at risk of leaving. Consider reaching out through Open Retention.");
        }

        // ================= production =================
        public static ReportTable Production(List<Deliverable> rows)
        {
            int scheduled = rows.Count(d => d.Status == DeliverableStatus.Scheduled);
            var unfinished = rows.Where(d => d.Status != DeliverableStatus.Scheduled).OrderBy(d => d.CreatedAt).ToList();

            var table = new ReportTable
            {
                Title = "Production Output Report",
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
                Summary = rows.Count + " deliverables, " + scheduled + " scheduled, " + unfinished.Count + " still in production"
            };

            table.Highlights.Add(Tile("Deliverables", rows.Count.ToString()));
            table.Highlights.Add(Tile("Scheduled for posting", scheduled + " (" + Pct(scheduled, rows.Count) + ")"));
            table.Highlights.Add(Tile("Still in production", unfinished.Count.ToString()));
            table.Highlights.Add(Tile("Oldest in production", unfinished.Count == 0 ? "-" : Math.Max((DateTime.Today - Local(unfinished[0].CreatedAt).Date).Days, 0) + " days"));

            ProductionFindings(table, rows, scheduled, unfinished);
            return table;
        }

        private static void ProductionFindings(ReportTable t, List<Deliverable> rows, int scheduled, List<Deliverable> unfinished)
        {
            if (rows.Count == 0)
            {
                t.Insights.Add("No deliverables were created in this period.");
                return;
            }

            t.Insights.Add(scheduled + " of " + rows.Count + " deliverables (" + Pct(scheduled, rows.Count) + ") are scheduled for posting; "
                           + unfinished.Count + " are still being worked on.");

            if (unfinished.Count > 0)
            {
                var stage = unfinished.GroupBy(d => Spaced(d.Status.ToString()))
                                      .Select(g => new { Name = g.Key, Count = g.Count() })
                                      .OrderByDescending(x => x.Count).First();
                t.Insights.Add("Most unfinished work is at " + stage.Name + ": " + stage.Count + " of " + unfinished.Count + " (" + Pct(stage.Count, unfinished.Count) + ").");

                var oldest = unfinished[0];
                int age = Math.Max((DateTime.Today - Local(oldest.CreatedAt).Date).Days, 0);
                t.Insights.Add("The longest-running deliverable is " + (oldest.CustomerName ?? "a customer") + "'s, " + Count(age, "day", "days") + " old and now at " + Spaced(oldest.Status.ToString()) + ".");

                if (age >= 14)
                    t.Actions.Add("Check on " + (oldest.CustomerName ?? "the customer") + "'s deliverable. It has been in production for " + age + " days.");
                if (stage.Count >= 3 && stage.Count * 100 / unfinished.Count >= 40)
                    t.Actions.Add(stage.Name + " is holding up " + stage.Count + " deliverables. Review who is responsible for that step and whether they have room to take more work.");
            }

            var platforms = rows.SelectMany(d => d.Platforms.Select(p => p.Platform.ToString()))
                                .GroupBy(p => p).Select(g => new { Name = g.Key, Count = g.Count() })
                                .OrderByDescending(x => x.Count).Take(3).ToList();
            if (platforms.Count > 0)
                t.Insights.Add("Platforms used: " + string.Join(", ", platforms.Select(x => x.Name + " " + x.Count)) + ".");

            int multi = rows.Count(d => d.Platforms.Count > 1);
            if (multi > 0) t.Insights.Add(multi + " of " + rows.Count + " (" + Pct(multi, rows.Count) + ") are posted on more than one platform.");

            var busiest = MostCommon(rows.SelectMany(d => new[] { d.VideographerName, d.EditorName, d.SocialMediaManagerName }));
            if (busiest.Value > 1) t.Insights.Add(busiest.Key + " is on the most deliverables: " + busiest.Value + " of " + rows.Count + ".");
        }

        // ================= contracts and their retainers =================
        private class ContractLine
        {
            public Contract Contract;
            public Retainer Retainer;
            public int DaysLeft;
            public decimal Fee;
            public decimal Percent;
            public decimal Net;
        }

        private static Retainer RetainerOf(Contract c, List<Retainer> retainers)
        {
            return retainers.Where(r => r.CustomerId == c.CustomerId)
                            .OrderBy(r => r.Status.ToString() == "Active" ? 0 : 1)
                            .ThenByDescending(r => r.StartDate)
                            .FirstOrDefault();
        }

        // Active contracts ending in the period, with the retainer each customer is on. Grouped by how soon they end.
        public static ReportTable Contracts(List<Contract> rows, List<Retainer> retainers)
        {
            DateTime today = DateTime.Today;
            var lines = rows.Select(c =>
            {
                Retainer r = RetainerOf(c, retainers);
                decimal fee = r != null && r.Tier != null ? r.Tier.MonthlyFee : 0;
                decimal percent = r != null && r.Promotion != null ? r.Promotion.PercentOff : 0;
                return new ContractLine
                {
                    Contract = c,
                    Retainer = r,
                    DaysLeft = (c.ExpiryDate.Date - today).Days,
                    Fee = fee,
                    Percent = percent,
                    Net = Math.Round(fee * (1 - percent / 100m), 2)
                };
            }).OrderBy(l => l.Contract.ExpiryDate).ToList();

            var columns = new List<string> { "Customer", "Contract", "Expires", "Days left", "Tier", "Monthly fee (PHP)", "Promotion", "Net monthly (PHP)", "Retainer" };
            Func<ContractLine, List<string>> cells = l => new List<string>
            {
                l.Contract.CustomerName ?? "",
                "v" + l.Contract.Version,
                Day(l.Contract.ExpiryDate),
                l.DaysLeft.ToString(),
                l.Retainer == null ? "No active retainer" : (l.Retainer.Tier != null ? l.Retainer.Tier.Name : ""),
                l.Retainer == null ? "" : Money(l.Fee),
                l.Retainer == null || l.Retainer.Promotion == null ? "" : l.Retainer.Promotion.Name + " (" + l.Percent.ToString("0.##") + "% off)",
                l.Retainer == null ? "" : Money(l.Net),
                l.Retainer == null ? "" : l.Retainer.Status.ToString()
            };

            var table = new ReportTable
            {
                Title = "Contracts & Retainers Report",
                Columns = columns,
                Rows = lines.Select(cells).ToList(),
                Summary = rows.Count == 1 ? "1 active contract ends in this period" : rows.Count + " active contracts end in this period"
            };

            // grouped by how soon the contract ends; empty groups are left out
            var groups = new[]
            {
                new { Heading = "Ending within 7 days", Items = lines.Where(l => l.DaysLeft <= 7).ToList() },
                new { Heading = "Ending in 8 to 30 days", Items = lines.Where(l => l.DaysLeft > 7 && l.DaysLeft <= 30).ToList() },
                new { Heading = "Ending later", Items = lines.Where(l => l.DaysLeft > 30).ToList() }
            };
            foreach (var group in groups)
            {
                if (group.Items.Count == 0) continue;
                table.Sections.Add(new ReportSection
                {
                    Heading = group.Heading,
                    Columns = columns,
                    Rows = group.Items.Select(cells).ToList(),
                    Footnote = Count(group.Items.Count, "contract", "contracts") + ". Monthly retainer revenue attached: " + Php(group.Items.Sum(l => l.Net)) + "."
                });
            }

            int soon = lines.Count(l => l.DaysLeft <= 7);
            int without = lines.Count(l => l.Retainer == null);
            table.Highlights.Add(Tile("Contracts ending", rows.Count.ToString()));
            table.Highlights.Add(Tile("Ending within 7 days", soon.ToString()));
            table.Highlights.Add(Tile("Monthly revenue attached", Php(lines.Sum(l => l.Net))));
            table.Highlights.Add(Tile("Without an active retainer", without.ToString()));

            ContractFindings(table, lines);
            return table;
        }

        private static void ContractFindings(ReportTable t, List<ContractLine> lines)
        {
            if (lines.Count == 0)
            {
                t.Insights.Add("No active contract ends in this period.");
                return;
            }

            decimal revenue = lines.Sum(l => l.Net);
            var first = lines[0];
            t.Insights.Add("The first to end is " + (first.Contract.CustomerName ?? "a customer") + " on " + Day(first.Contract.ExpiryDate) + " ("
                           + (first.DaysLeft <= 0 ? "today or already past" : first.DaysLeft == 1 ? "in 1 day" : "in " + first.DaysLeft + " days") + ").");

            var withRetainer = lines.Where(l => l.Retainer != null).ToList();
            var soonLines = lines.Where(l => l.DaysLeft <= 7).ToList();
            if (revenue > 0)
            {
                decimal soonRevenue = soonLines.Sum(l => l.Net);
                t.Insights.Add(Php(revenue) + " of monthly retainer revenue from " + Count(withRetainer.Count, "retainer", "retainers") + " is tied to these contracts"
                               + (soonRevenue > 0 ? ", " + Php(soonRevenue) + " of it ending within 7 days." : "."));
            }

            int promo = withRetainer.Count(l => l.Percent > 0);
            if (withRetainer.Count > 0 && promo > 0)
                t.Insights.Add(promo + " of " + withRetainer.Count + " retainers already have a promotion, which lowers what the agency collects each month.");

            var paused = withRetainer.Where(l => l.Retainer.Status.ToString() == "Paused").ToList();
            var without = lines.Where(l => l.Retainer == null).ToList();
            if (paused.Count > 0)
                t.Insights.Add(Count(paused.Count, "retainer is", "retainers are") + " paused (" + Names(paused.Select(l => l.Contract.CustomerName), 3) + ").");
            if (without.Count > 0)
                t.Insights.Add(Count(without.Count, "contract has", "contracts have") + " no active retainer (" + Names(without.Select(l => l.Contract.CustomerName), 3) + ").");

            if (soonLines.Count > 0)
                t.Actions.Add("Start renewal conversations now with " + Names(soonLines.Select(l => l.Contract.CustomerName), 4) + ". Their contracts end within 7 days.");
            if (paused.Count > 0)
                t.Actions.Add("Resolve the paused retainers (" + Names(paused.Select(l => l.Contract.CustomerName), 3) + ") before renewing, since a paused retainer usually means an unpaid month.");
            if (without.Count > 0)
                t.Actions.Add("Set up a retainer for " + Names(without.Select(l => l.Contract.CustomerName), 3) + ", or confirm that the contract should end.");
        }

        // ================= every customer, grouped by status =================
        public static ReportTable Customers(List<Customer> rows)
        {
            var byStatus = rows.GroupBy(c => c.Status.ToString()).Select(g => g.Key + " " + g.Count()).ToList();
            return new ReportTable
            {
                Title = "Customers Report",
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
                Summary = rows.Count + " customers" + (byStatus.Count > 0 ? ": " + string.Join(", ", byStatus) : "")
            };
        }

        // ================= content requests =================
        public static ReportTable Requests(List<ContentRequest> rows)
        {
            var approved = rows.Where(r => r.Status == ContentRequestStatus.Approved).ToList();
            var rejected = rows.Where(r => r.Status == ContentRequestStatus.Rejected).ToList();
            var pending = rows.Where(r => r.Status == ContentRequestStatus.Pending).OrderBy(r => r.CreatedAt).ToList();

            var table = new ReportTable
            {
                Title = "Content Requests Report",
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
                Summary = rows.Count + " requests: " + approved.Count + " approved, " + pending.Count + " pending, " + rejected.Count + " rejected"
            };

            table.Highlights.Add(Tile("Requests", rows.Count.ToString()));
            table.Highlights.Add(Tile("Approved", approved.Count.ToString()));
            table.Highlights.Add(Tile("Pending review", pending.Count.ToString()));
            table.Highlights.Add(Tile("Rejected", rejected.Count.ToString()));

            RequestFindings(table, rows, approved, rejected, pending);
            return table;
        }

        private static void RequestFindings(ReportTable t, List<ContentRequest> rows, List<ContentRequest> approved, List<ContentRequest> rejected, List<ContentRequest> pending)
        {
            if (rows.Count == 0)
            {
                t.Insights.Add("No content requests were made in this period.");
                return;
            }

            int reviewed = approved.Count + rejected.Count;
            if (reviewed > 0)
                t.Insights.Add(Pct(approved.Count, reviewed) + " of the reviewed requests were approved (" + approved.Count + " of " + reviewed + "), and "
                               + Pct(rejected.Count, reviewed) + " were rejected.");

            if (pending.Count > 0)
            {
                int age = Math.Max((DateTime.Today - Local(pending[0].CreatedAt).Date).Days, 0);
                t.Insights.Add(Count(pending.Count, "request is", "requests are") + " still waiting for review. The oldest has waited " + Count(age, "day", "days") + ".");

                var dueSoon = pending.Where(r => r.DueDate.HasValue && r.DueDate.Value.Date <= DateTime.Today.AddDays(7)).ToList();
                if (dueSoon.Count > 0)
                    t.Actions.Add("Review " + Count(dueSoon.Count, "pending request", "pending requests") + " from " + Names(dueSoon.Select(r => r.CustomerName), 3) + ". They are due within 7 days.");
                else if (age >= 7)
                    t.Actions.Add("Review the pending requests. The oldest has been waiting " + age + " days.");
            }

            var customers = rows.GroupBy(r => r.CustomerName ?? "Unknown")
                                .Select(g => new { Name = g.Key, Count = g.Count() })
                                .OrderByDescending(x => x.Count).ToList();
            if (customers[0].Count > 1)
                t.Insights.Add(customers[0].Name + " made the most requests: " + customers[0].Count + " of " + rows.Count + " (" + Pct(customers[0].Count, rows.Count) + ").");

            var rejectedFor = rejected.GroupBy(r => r.CustomerName ?? "Unknown")
                                      .Select(g => new { Name = g.Key, Count = g.Count() })
                                      .Where(x => x.Count >= 2).ToList();
            if (rejectedFor.Count > 0)
                t.Actions.Add("Requests from " + Names(rejectedFor.Select(x => x.Name), 3) + " were rejected more than once. Agree on what a good brief looks like with them.");
        }

        // ================= customer retention actions =================
        // Promotions offered or taken back and the emails sent about them, one table for each kind of action
        public static ReportTable Retention(List<RetentionAction> rows)
        {
            Func<string, List<RetentionAction>> kind = type => rows.Where(a => a.ActionType.ToString() == type).ToList();
            var offered = kind("Offered");
            var removed = kind("Removed");
            var emailed = kind("Emailed");
            var failed = kind("EmailFailed");

            string[] sectionColumns = { "Date", "Customer", "Promotion", "Reason", "By" };
            Func<RetentionAction, List<string>> cells = a => new List<string>
            {
                Day(Local(a.PerformedAt)),
                a.CustomerName ?? "",
                string.IsNullOrEmpty(a.PromotionName) ? "" : a.PromotionName + " (" + a.PercentOff.ToString("0.##") + "% off)",
                a.Reason ?? "",
                a.PerformedByName ?? ""
            };

            var table = new ReportTable
            {
                Title = "Retention Report",
                Columns = new List<string> { "Date", "Customer", "Action", "Promotion", "Reason", "By" },
                Rows = rows.OrderBy(a => a.PerformedAt).Select(a => new List<string>
                {
                    Day(Local(a.PerformedAt)),
                    a.CustomerName ?? "",
                    a.ActionType.ToString() == "EmailFailed" ? "Email failed" : a.ActionType.ToString(),
                    string.IsNullOrEmpty(a.PromotionName) ? "" : a.PromotionName + " (" + a.PercentOff.ToString("0.##") + "% off)",
                    a.Reason ?? "",
                    a.PerformedByName ?? ""
                }).ToList(),
                Summary = rows.Count + " actions: " + offered.Count + " promotions offered, " + removed.Count + " removed, " + emailed.Count + " emails sent"
                        + (failed.Count > 0 ? ", " + failed.Count + " failed" : "")
            };

            var parts = new[]
            {
                new { Heading = "Promotions Offered", Items = offered, One = "promotion offered", Many = "promotions offered" },
                new { Heading = "Promotions Removed", Items = removed, One = "promotion removed", Many = "promotions removed" },
                new { Heading = "Emails Sent", Items = emailed, One = "email sent", Many = "emails sent" },
                new { Heading = "Emails Failed", Items = failed, One = "email failed", Many = "emails failed" }
            };
            foreach (var part in parts)
            {
                if (part.Items.Count == 0) continue;
                table.Sections.Add(new ReportSection
                {
                    Heading = part.Heading,
                    Columns = sectionColumns.ToList(),
                    Rows = part.Items.OrderBy(a => a.PerformedAt).Select(cells).ToList(),
                    Footnote = Count(part.Items.Count, part.One, part.Many) + " for " + Count(part.Items.Select(a => a.CustomerId).Distinct().Count(), "customer", "customers") + "."
                });
            }

            int attempts = emailed.Count + failed.Count;
            table.Highlights.Add(Tile("Actions taken", rows.Count.ToString()));
            table.Highlights.Add(Tile("Promotions offered", offered.Count.ToString()));
            table.Highlights.Add(Tile("Customers reached", rows.Select(a => a.CustomerId).Distinct().Count().ToString()));
            table.Highlights.Add(Tile("Emails delivered", attempts == 0 ? "-" : emailed.Count + " of " + attempts));

            RetentionFindings(table, rows, offered, removed, emailed, failed);
            return table;
        }

        private static void RetentionFindings(ReportTable t, List<RetentionAction> rows, List<RetentionAction> offered, List<RetentionAction> removed,
                                              List<RetentionAction> emailed, List<RetentionAction> failed)
        {
            if (rows.Count == 0)
            {
                t.Insights.Add("No retention actions were taken in this period.");
                return;
            }

            t.Insights.Add(Count(offered.Count, "promotion was", "promotions were") + " offered and " + removed.Count + " taken back across "
                           + Count(rows.Select(a => a.CustomerId).Distinct().Count(), "customer", "customers") + ".");

            if (offered.Count > 0)
            {
                decimal average = offered.Average(a => a.PercentOff);
                t.Insights.Add("Offers averaged " + average.ToString("0.#") + "% off, from " + offered.Min(a => a.PercentOff).ToString("0.##") + "% to "
                               + offered.Max(a => a.PercentOff).ToString("0.##") + "%.");
            }

            int attempts = emailed.Count + failed.Count;
            if (attempts > 0)
                t.Insights.Add(emailed.Count + " of " + attempts + " emails (" + Pct(emailed.Count, attempts) + ") were delivered.");

            var repeat = rows.GroupBy(a => a.CustomerName ?? "Unknown")
                             .Select(g => new { Name = g.Key, Count = g.Count(a => a.ActionType.ToString() == "Offered") })
                             .Where(x => x.Count >= 2).ToList();
            if (repeat.Count > 0)
                t.Insights.Add(Names(repeat.Select(x => x.Name), 3) + " received more than one offer in this period.");

            var busiest = MostCommon(rows.Select(a => a.PerformedByName));
            if (busiest.Value > 1 && rows.Select(a => a.PerformedByName).Distinct().Count() > 1)
                t.Insights.Add(busiest.Key + " took the most actions: " + busiest.Value + " of " + rows.Count + " (" + Pct(busiest.Value, rows.Count) + ").");

            if (failed.Count > 0)
                t.Actions.Add(Count(failed.Count, "email", "emails") + " could not be sent (" + Names(failed.Select(a => a.CustomerName), 3) + "). Check their email addresses, or tell them about the offer another way.");
            if (offered.Count > 0 && emailed.Count == 0 && failed.Count == 0)
                t.Actions.Add("No emails are recorded for these offers. If the customers have not been told, let them know so the offer reaches them.");
        }
    }
}