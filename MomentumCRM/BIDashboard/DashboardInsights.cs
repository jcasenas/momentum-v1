using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.Models;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Helpers
{
    // What a Business Intelligence card says about its data: a short line for the card, a longer
    // explanation and the underlying rows for the detail window, and the page the card belongs to.
    public class ChartInsight
    {
        public string Title = "";
        public string Short = "";
        public List<string> Detail = new List<string>();
        public List<string[]> Rows = new List<string[]>();     // { item, value }
        public string ValueHeader = "Value";
        public string OpenPage = "";                           // the menu item the card leads to

        // The records that support the chart, shown as a table in the detail window.
        // Either ReportKind + From + To (the API's report of that kind), or TableColumns + TableRows already in hand.
        public string TableTitle = "Supporting records";
        public string ReportKind = "";
        public DateTime From;
        public DateTime To;
        public List<string> TableColumns;
        public List<List<string>> TableRows;

        // Columns of that table to offer as drop-down filters (up to three), by the header the API gives them
        public string[] FilterColumns = new string[0];

        // Open Retention: customerId -> why they are at risk (the Business Intelligence basis for an offer).
        // Null, or empty, means this chart has no Open Retention button.
        public Dictionary<int, string> AtRisk;
    }

    public static class DashboardInsights
    {
        private static string Compact(decimal v)
        {
            if (v >= 1000000) return (v / 1000000).ToString("0.#") + "M";
            if (v >= 1000) return (v / 1000).ToString("0.#") + "K";
            return v.ToString("0");
        }

        private static string Php(decimal v)
        {
            return "PHP " + Compact(v);
        }

        private static string Percent(double part, double whole)
        {
            return whole <= 0 ? "0%" : (part * 100 / whole).ToString("0") + "%";
        }

        private static string Days(int n)
        {
            return n == 1 ? "1 day" : n + " days";
        }

        // Content output per week
        public static ChartInsight Output(DashboardView d)
        {
            var weeks = d.OutputByWeek ?? new List<WeekCount>();
            var x = new ChartInsight
            {
                Title = "Content Output Volume",
                OpenPage = "Production",
                ValueHeader = "Videos",
                TableTitle = "Deliverables created in this period",
                ReportKind = "production",
                FilterColumns = new[] { "Status", "Customer" },
                From = d.RangeFrom != default(DateTime) ? d.RangeFrom : (weeks.Count > 0 ? weeks[0].WeekStart : DateTime.Today.AddDays(-42)),
                To = d.RangeTo != default(DateTime) ? d.RangeTo : DateTime.Today
            };
            foreach (WeekCount w in weeks) x.Rows.Add(new[] { "Week of " + w.WeekStart.ToString("MMM d"), w.Count.ToString() });

            int total = weeks.Sum(w => w.Count);
            if (weeks.Count == 0 || total == 0)
            {
                x.Short = "No videos were scheduled in this period yet.";
                x.Detail.Add("Output counts deliverables by the week they were created. Nothing was created in this period.");
                return x;
            }

            double average = (double)total / weeks.Count;
            WeekCount busiest = weeks.OrderByDescending(w => w.Count).First();
            int latest = weeks[weeks.Count - 1].Count;

            string trend = "";
            if (weeks.Count > 1)
            {
                int before = weeks[weeks.Count - 2].Count;
                if (before > 0 && latest != before)
                    trend = (latest > before ? " Up " : " Down ") + Math.Abs(latest - before) * 100 / before + "% on the week before.";
                else if (before == 0 && latest > 0)
                    trend = " Up from none the week before.";
            }

            x.Short = "Averaging " + average.ToString("0.#") + " videos a week; latest week " + latest + "." + trend;
            x.Detail.Add(total + " videos were created in " + weeks.Count + " weeks, an average of " + average.ToString("0.#") + " a week.");
            x.Detail.Add("Busiest week: " + busiest.WeekStart.ToString("MMM d") + " with " + busiest.Count + ". The latest week has " + latest + " so far." + trend);
            x.Detail.Add("A falling line means less is entering production: check whether requests are being approved in time.");
            return x;
        }

        // Share of deliverables per platform
        public static ChartInsight Platforms(DashboardView d)
        {
            var list = d.Platforms ?? new List<LabelCount>();
            var x = new ChartInsight
            {
                Title = "Platform Distribution",
                OpenPage = "Production",
                ValueHeader = "Deliverables",
                TableTitle = "Deliverables created in this period",
                ReportKind = "production",
                FilterColumns = new[] { "Status", "Customer" },
                From = d.RangeFrom != default(DateTime) ? d.RangeFrom : ((d.OutputByWeek != null && d.OutputByWeek.Count > 0) ? d.OutputByWeek[0].WeekStart : DateTime.Today.AddDays(-42)),
                To = d.RangeTo != default(DateTime) ? d.RangeTo : DateTime.Today
            };
            int total = list.Sum(p => p.Count);
            foreach (LabelCount p in list.OrderByDescending(p => p.Count))
                x.Rows.Add(new[] { p.Label, p.Count + "  (" + Percent(p.Count, total) + ")" });

            if (total == 0)
            {
                x.Short = "No deliverables in this period yet.";
                x.Detail.Add("Once deliverables are added to approved requests, this shows which platforms they are made for.");
                return x;
            }

            LabelCount top = list.OrderByDescending(p => p.Count).First();
            x.Short = top.Label + " leads with " + Percent(top.Count, total) + " of " + total + " deliverables.";
            x.Detail.Add(top.Label + " is the most used platform: " + top.Count + " of " + total + " deliverables (" + Percent(top.Count, total) + ").");
            if (list.Count(p => p.Count > 0) == 1)
                x.Detail.Add("Every deliverable targets one platform. Customers may be missing reach elsewhere.");
            else if (top.Count * 100.0 / total >= 60)
                x.Detail.Add("Most output depends on one platform. Consider spreading work across more channels.");
            else
                x.Detail.Add("Output is spread across " + list.Count(p => p.Count > 0) + " platforms.");
            return x;
        }

        // Where deliverables are waiting in the workflow
        public static ChartInsight Pipeline(DashboardView d)
        {
            var list = d.Pipeline ?? new List<LabelCount>();
            var x = new ChartInsight
            {
                Title = "Workflow Bottlenecks",
                OpenPage = "Production",
                ValueHeader = "Deliverables",
                TableTitle = "Deliverables created in the last 12 months",
                ReportKind = "production",
                FilterColumns = new[] { "Status", "Customer", "Editor" },
                From = DateTime.Today.AddMonths(-12),
                To = DateTime.Today
            };
            foreach (LabelCount p in list) x.Rows.Add(new[] { TextUtil.Humanize(p.Label), p.Count.ToString() });

            // Scheduled work is finished, so it can't be a bottleneck
            var waiting = list.Where(p => !string.Equals(p.Label, "Scheduled", StringComparison.OrdinalIgnoreCase) && p.Count > 0).ToList();
            int open = waiting.Sum(p => p.Count);
            if (open == 0)
            {
                x.Short = "Nothing is waiting in production right now.";
                x.Detail.Add("Every deliverable is scheduled, or none have been added yet.");
                return x;
            }

            LabelCount worst = waiting.OrderByDescending(p => p.Count).First();
            string step = TextUtil.Humanize(worst.Label);
            x.Short = "Most work is waiting at " + step + ": " + worst.Count + " of " + open + " open.";
            x.Detail.Add(open + " deliverables are still in progress. The biggest queue is " + step + " with " + worst.Count + " (" + Percent(worst.Count, open) + ").");
            if (worst.Count * 3 >= open && open >= 3)
                x.Detail.Add("More than a third of open work sits in one step. Check who is assigned to it and whether it needs more hands.");
            else
                x.Detail.Add("The work is fairly evenly spread, so no single step is holding things up.");
            return x;
        }

        // Revenue collected against what active retainers should bring in
        public static ChartInsight Revenue(DashboardView d)
        {
            var months = d.Revenue ?? new List<MonthAmount>();
            var x = new ChartInsight
            {
                Title = "Monthly Retainer Revenue vs Target",
                OpenPage = "Payments",
                ValueHeader = "Collected",
                TableTitle = "Payments received (by date paid)",
                ReportKind = "payments",
                FilterColumns = new[] { "Month", "Tier", "Status" },
                From = d.RangeFrom != default(DateTime) ? d.RangeFrom : (months.Count > 0 ? months[0].Month : new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-5)),
                To = d.RangeTo != default(DateTime) ? d.RangeTo : DateTime.Today
            };
            foreach (MonthAmount m in months)
                x.Rows.Add(new[] { m.Month.ToString("MMMM yyyy"), Php(m.Amount) + "  (" + Percent((double)m.Amount, (double)d.RevenueTarget) + ")" });
            x.Rows.Add(new[] { "Target a month", Php(d.RevenueTarget) });

            if (months.Count == 0 || d.RevenueTotal <= 0)
            {
                x.Short = "No payments recorded yet. Target is " + Php(d.RevenueTarget) + " a month.";
                x.Detail.Add("Active retainers should bring in " + Php(d.RevenueTarget) + " a month. Record payments to see how you compare.");
                return x;
            }

            decimal average = d.RevenueTotal / months.Count;
            MonthAmount best = months.OrderByDescending(m => m.Amount).First();
            MonthAmount last = months[months.Count - 1];
            string against = d.RevenueTarget > 0 ? Percent((double)average, (double)d.RevenueTarget) + " of target" : "no target yet";

            x.Short = "Averaging " + Php(average) + " a month, " + against + ".";
            x.Detail.Add(Php(d.RevenueTotal) + " collected in " + months.Count + " months, an average of " + Php(average) + " (" + against + ").");
            x.Detail.Add("Best month: " + best.Month.ToString("MMMM") + " with " + Php(best.Amount) + ". "
                         + last.Month.ToString("MMMM") + " stands at " + Php(last.Amount) + " (the current month may still be in progress).");

            if (months.Count >= 4)
            {
                decimal recent = months.Skip(months.Count - 3).Average(m => m.Amount);
                decimal earlier = months.Take(months.Count - 3).Average(m => m.Amount);
                if (earlier > 0)
                {
                    int change = (int)Math.Round((double)((recent - earlier) * 100 / earlier));
                    x.Detail.Add("Trend: the last 3 months average " + Php(recent) + ", " + (change >= 0 ? "up " : "down ") + Math.Abs(change) + "% on the months before.");
                }
            }

            if (d.RevenueTarget > 0)
                x.Detail.Add("Forecast: if every active retainer pays, next month brings " + Php(d.RevenueTarget)
                             + (average < d.RevenueTarget ? ". At the pace so far you collect " + Php(d.RevenueTarget - average) + " less than that, so follow up on pending payments." : "."));
            return x;
        }

        // Contracts about to end
        public static ChartInsight Contracts(DashboardView d)
        {
            var list = d.ExpiringContracts ?? new List<ExpiringContract>();
            var x = new ChartInsight
            {
                Title = "Contracts expiring within 30 days",
                OpenPage = "Retainers & Contracts",
                ValueHeader = "Ends",
                TableTitle = "Active contracts ending in the next 30 days",
                ReportKind = "contracts",
                From = DateTime.Today,
                To = DateTime.Today.AddDays(30)
            };
            foreach (ExpiringContract c in list.OrderBy(c => c.DaysLeft))
                x.Rows.Add(new[] { c.CustomerName, c.ExpiryDate.ToString("MMM d") + "  (" + Days(c.DaysLeft) + ")" });

            if (list.Count == 0)
            {
                x.Short = "No contract ends in the next 30 days.";
                x.Detail.Add("Every active contract runs beyond the next 30 days.");
                return x;
            }

            ExpiringContract next = list.OrderBy(c => c.DaysLeft).First();
            int urgent = list.Count(c => c.DaysLeft <= 7);
            x.Short = "Next to end: " + next.CustomerName + " in " + Days(next.DaysLeft) + ".";
            x.Detail.Add(list.Count + (list.Count == 1 ? " contract ends" : " contracts end") + " within 30 days. The first is " + next.CustomerName + " on " + next.ExpiryDate.ToString("MMM d") + ".");
            if (urgent > 0)
                x.Detail.Add(urgent + (urgent == 1 ? " ends" : " end") + " within a week. Reach out now to renew before the customer lapses.");
            else
                x.Detail.Add("None ends this week, so there is time to prepare renewals.");
            return x;
        }

        // Overdue payments by stage of the agency's payment policy (Settings > Payment Policy)
        public static ChartInsight Lapse(List<Payment> overdue)
        {
            var list = overdue ?? new List<Payment>();
            var x = new ChartInsight { Title = "Payment Lapse", OpenPage = "Payments", ValueHeader = "Value", TableTitle = "Overdue payments, oldest first", FilterColumns = new[] { "Stage", "Retainer" } };
            x.TableColumns = new List<string> { "Customer", "Unpaid month", "Amount (PHP)", "Days late", "Stage", "Retainer" };
            x.TableRows = list.OrderByDescending(i => i.DaysOverdue).Select(i => new List<string>
            {
                i.CustomerName ?? "",
                i.ForMonth.ToString("MMMM yyyy"),
                i.Amount.ToString("N2"),
                i.DaysOverdue.ToString(),
                i.Stage == "Terminate" ? "Terminate" : i.Stage == "Pause" ? "Pause" : i.Stage == "Reminder" ? "Reminder" : "Within grace",
                i.IsLapsePaused ? "Paused" : "Active"
            }).ToList();

            int reminder = list.Count(i => i.Stage == "Reminder");
            int pause = list.Count(i => i.Stage == "Pause");
            int terminate = list.Count(i => i.Stage == "Terminate");
            int grace = list.Count - reminder - pause - terminate;
            decimal unpaid = list.Sum(i => i.Amount);

            x.Rows.Add(new[] { "Within grace", grace.ToString() });
            x.Rows.Add(new[] { "Reminder stage", reminder.ToString() });
            x.Rows.Add(new[] { "Pause stage", pause.ToString() });
            x.Rows.Add(new[] { "Terminate stage", terminate.ToString() });
            x.Rows.Add(new[] { "Total unpaid", Php(unpaid) });

            if (list.Count == 0)
            {
                x.Short = "No overdue payments.";
                x.Detail.Add("Every active retainer is paid up to date.");
                return x;
            }

            // The ones the Admin has to decide on, oldest first
            foreach (Payment i in list.Where(i => i.Stage == "Terminate" || i.Stage == "Pause").OrderByDescending(i => i.DaysOverdue).Take(6))
                x.Rows.Add(new[] { i.CustomerName + " (" + (i.Stage == "Terminate" ? "terminate" : "pause") + ")", Days(i.DaysOverdue) + " late" });

            int decide = pause + terminate;
            Payment oldest = list.OrderByDescending(i => i.DaysOverdue).First();
            x.Short = list.Count + (list.Count == 1 ? " retainer is" : " retainers are") + " overdue, " + Php(unpaid) + " unpaid"
                      + (decide > 0 ? "; " + decide + " need a decision." : ".");
            x.Detail.Add(list.Count + (list.Count == 1 ? " retainer has" : " retainers have") + " an unpaid month, " + Php(unpaid) + " in total. The longest is "
                         + oldest.CustomerName + " at " + Days(oldest.DaysOverdue) + ".");
            if (terminate > 0)
                x.Detail.Add(terminate + (terminate == 1 ? " customer has" : " customers have") + " reached the terminate stage. The Admin approves ending the contract in Notifications.");
            if (pause > 0)
                x.Detail.Add(pause + (pause == 1 ? " customer has" : " customers have") + " reached the pause stage. Work stays paused until the payment is settled.");
            if (decide == 0)
                x.Detail.Add("Nobody has reached the pause or terminate stage yet. Reminders are enough for now.");
            x.Detail.Add("The stage days are set per agency in Settings > Payment Policy.");
            return x;
        }

        // =============== the four number cards on top of the Dashboard ===============
        // Each opens the detail window: a small breakdown, what it means, and a preview of the records behind the number.
        // Everything comes from the lists the Dashboard already loaded, so it works on every plan and needs no extra API call.
        private static readonly Color KpiRed = ColorTranslator.FromHtml("#E0525E");
        private static readonly Color KpiAmber = ColorTranslator.FromHtml("#F0A23C");
        private static readonly Color KpiPurple = ColorTranslator.FromHtml("#8E5BD1");
        private static readonly Color KpiPale = ColorTranslator.FromHtml("#C1CEF5");
        private static readonly Color KpiPink = ColorTranslator.FromHtml("#EF6A93");

        // index: 0 Active Customers, 1 Pending Approvals, 2 Open Interactions, 3 Contracts Expiring (the order of the cards)
        public static ChartInsight Kpi(int index, DashboardView d, out ChartCard card)
        {
            switch (index)
            {
                case 0: return KpiCustomers(d, out card);
                case 1: return KpiRequests(d, out card);
                case 2: return KpiInteractions(d, out card);
                default: return KpiContracts(d, out card);
            }
        }

        private static ChartCard NewCard(string eyebrow, string title, string big, string sub, string[] labels, double[] values, string[] right, Color[] colors)
        {
            return new ChartCard
            {
                Eyebrow = eyebrow,
                Title = title,
                BigText = big,
                SubText = sub,
                Kind = ChartKind.Rows,
                BarsInRows = true,
                Labels = labels,
                Values = values,
                RightTexts = right,
                Colors = colors
            };
        }

        private static Dictionary<int, string> CustomerNames(DashboardView d)
        {
            var names = new Dictionary<int, string>();
            foreach (Customer c in d.Customers ?? new List<Customer>()) names[c.CustomerId] = c.Name;
            return names;
        }

        // The name the API filled in, or the one from the customer list
        private static string NameFor(Dictionary<int, string> names, int customerId, string given)
        {
            if (!string.IsNullOrEmpty(given)) return given;
            string name;
            return names.TryGetValue(customerId, out name) ? name : "";
        }

        // A column nobody has a value for (Branch on a tenant without branching) is left out of the table
        private static void DropEmptyColumns(List<string> columns, List<List<string>> rows)
        {
            for (int c = columns.Count - 1; c >= 1; c--)
            {
                int at = c;
                if (rows.Count == 0 || !rows.All(r => string.IsNullOrEmpty(r[at]))) continue;
                columns.RemoveAt(at);
                foreach (var r in rows) r.RemoveAt(at);
            }
        }

        private static string OneLine(string text, int max)
        {
            string t = (text ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
            return t.Length > max ? t.Substring(0, max) + "..." : t;
        }

        private static string CountOf(int n, string one, string many)
        {
            return n + " " + (n == 1 ? one : many);
        }

        // ---------- Active Customers ----------
        private static ChartInsight KpiCustomers(DashboardView d, out ChartCard card)
        {
            var all = d.Customers ?? new List<Customer>();
            var active = all.Where(c => c.Status == CustomerStatus.Active).OrderBy(c => c.Name).ToList();
            int prospects = all.Count(c => c.Status == CustomerStatus.Prospect);
            int paused = all.Count(c => c.Status == CustomerStatus.Paused);
            int churned = all.Count(c => c.Status == CustomerStatus.Churned);

            var x = new ChartInsight
            {
                Title = "Active Customers",
                OpenPage = "Customers",
                ValueHeader = "Customers",
                TableTitle = "Active customers",
                FilterColumns = new[] { "Content type", "Branch", "Manager" }
            };
            x.TableColumns = new List<string> { "Customer", "Content type", "Since", "Branch", "Manager", "Tier" };
            x.TableRows = active.Select(c => new List<string>
            {
                c.Name,
                TextUtil.Humanize(c.ContentType.ToString()),
                c.DateAdded.ToString("MMM d, yyyy"),
                c.BranchName ?? "",
                c.ManagerName ?? "",
                c.TierName ?? ""
            }).ToList();
            DropEmptyColumns(x.TableColumns, x.TableRows);

            x.Rows.Add(new[] { "Active", active.Count.ToString() });
            x.Rows.Add(new[] { "Prospects", prospects.ToString() });
            x.Rows.Add(new[] { "Paused", paused.ToString() });
            x.Rows.Add(new[] { "Churned", churned.ToString() });
            x.Rows.Add(new[] { "Added in this range", d.NewCustomers.ToString() });

            var byType = active.GroupBy(c => c.ContentType.ToString())
                               .Select(g => new { Type = g.Key, Count = g.Count() })
                               .OrderByDescending(g => g.Count).ThenBy(g => g.Type)
                               .Take(5).ToList();
            card = NewCard("Overview", "Active customers by content type", active.Count.ToString(), active.Count == 1 ? "customer" : "customers",
                           byType.Select(t => TextUtil.Humanize(t.Type)).ToArray(),
                           byType.Select(t => (double)t.Count).ToArray(),
                           byType.Select(t => t.Count + "  (" + Percent(t.Count, active.Count) + ")").ToArray(),
                           new[] { Theme.Base, KpiPurple, KpiPink, KpiAmber, KpiPale });

            if (all.Count == 0)
            {
                x.Short = "No customers yet.";
                x.Detail.Add("Add customers to see who is active.");
                return x;
            }

            x.Short = active.Count + " of " + all.Count + " customers are Active"
                      + (d.NewCustomers > 0 ? "; " + d.NewCustomers + " joined in this range." : ".");
            x.Detail.Add(CountOf(active.Count, "customer is", "customers are") + " Active (" + Percent(active.Count, all.Count) + " of " + all.Count + "). "
                         + CountOf(prospects, "prospect is", "prospects are") + " still waiting to sign.");
            if (byType.Count > 0)
                x.Detail.Add("Most active customers are in " + TextUtil.Humanize(byType[0].Type) + " (" + byType[0].Count + "). Spread across only a few content types means the agency depends on those niches.");
            if (paused + churned > 0)
                x.Detail.Add(CountOf(paused + churned, "customer is", "customers are") + " Paused or Churned. A follow-up can win them back.");
            if (d.RangeFrom != default(DateTime))
                x.Detail.Add(CountOf(d.NewCustomers, "customer was", "customers were") + " added between " + d.RangeFrom.ToString("MMM d") + " and " + d.RangeTo.ToString("MMM d") + ".");
            return x;
        }

        // ---------- Pending Approvals ----------
        private static string DueBucket(DateTime? due, DateTime today)
        {
            if (!due.HasValue) return "No due date";
            DateTime day = due.Value.Date;
            if (day < today) return "Overdue";
            return day <= today.AddDays(7) ? "This week" : "Later";
        }

        private static string DueText(DateTime? due, DateTime today)
        {
            if (!due.HasValue) return "-";
            int diff = (due.Value.Date - today).Days;
            string when = diff < 0 ? Days(-diff) + " overdue" : diff == 0 ? "today" : "in " + Days(diff);
            return due.Value.ToString("MMM d, yyyy") + " (" + when + ")";
        }

        private static ChartInsight KpiRequests(DashboardView d, out ChartCard card)
        {
            var list = d.Requests ?? new List<ContentRequest>();
            var names = CustomerNames(d);
            DateTime today = DateTime.Today;

            int overdue = list.Count(r => DueBucket(r.DueDate, today) == "Overdue");
            int week = list.Count(r => DueBucket(r.DueDate, today) == "This week");
            int later = list.Count(r => DueBucket(r.DueDate, today) == "Later");
            int none = list.Count(r => DueBucket(r.DueDate, today) == "No due date");

            var x = new ChartInsight
            {
                Title = "Pending Approvals",
                OpenPage = "Content Requests",
                ValueHeader = "Requests",
                TableTitle = "Content requests waiting for approval",
                FilterColumns = new[] { "Urgency", "Customer" }
            };
            x.TableColumns = new List<string> { "Customer", "Request", "Requested by", "Due date", "Urgency" };
            x.TableRows = list.OrderBy(r => r.DueDate.HasValue ? r.DueDate.Value : DateTime.MaxValue)
                              .Select(r => new List<string>
                              {
                                  NameFor(names, r.CustomerId, r.CustomerName),
                                  OneLine(r.Brief, 70),
                                  r.RequestedByName ?? "",
                                  DueText(r.DueDate, today),
                                  DueBucket(r.DueDate, today)
                              }).ToList();
            DropEmptyColumns(x.TableColumns, x.TableRows);

            x.Rows.Add(new[] { "Past their due date", overdue.ToString() });
            x.Rows.Add(new[] { "Due within 7 days", week.ToString() });
            x.Rows.Add(new[] { "Due later", later.ToString() });
            x.Rows.Add(new[] { "No due date", none.ToString() });

            card = NewCard("Approvals", "Pending requests by due date", list.Count.ToString(), "waiting",
                           new[] { "Past their due date", "Due within 7 days", "Due later", "No due date" },
                           new[] { (double)overdue, week, later, none },
                           new[] { overdue.ToString(), week.ToString(), later.ToString(), none.ToString() },
                           new[] { KpiRed, KpiAmber, Theme.Base, KpiPale });

            if (list.Count == 0)
            {
                x.Short = "Nothing is waiting for approval.";
                x.Detail.Add("Every content request has been approved or rejected.");
                return x;
            }

            int soon = overdue + week;
            x.Short = CountOf(list.Count, "request is", "requests are") + " waiting for approval" + (soon > 0 ? "; " + soon + " due within 7 days." : ".");
            x.Detail.Add(CountOf(list.Count, "content request needs", "content requests need") + " a decision. Production can't start on a request until it is approved.");
            if (overdue > 0)
                x.Detail.Add(CountOf(overdue, "request is", "requests are") + " already past the due date. Decide on these first, or the customer's deadline is missed before work begins.");
            else if (week > 0)
                x.Detail.Add(CountOf(week, "request is", "requests are") + " due within the week. None is late yet.");
            else
                x.Detail.Add("None is due within the next 7 days, so there is time to review them properly.");
            return x;
        }

        // ---------- Open Interactions ----------
        private static string KindOf(CustomerInteraction i)
        {
            if (i.Type.ToString() == "Feedback") return i.Sentiment.ToString() == "Negative" ? "Complaint" : "Feedback";
            return "Inquiry";
        }

        private static ChartInsight KpiInteractions(DashboardView d, out ChartCard card)
        {
            var list = d.Interactions ?? new List<CustomerInteraction>();
            var names = CustomerNames(d);

            int complaints = list.Count(i => KindOf(i) == "Complaint");
            int inquiries = list.Count(i => KindOf(i) == "Inquiry");
            int feedback = list.Count(i => KindOf(i) == "Feedback");
            int notPicked = list.Count(i => i.Status == InteractionStatus.Open);
            int inProgress = list.Count - notPicked;

            var x = new ChartInsight
            {
                Title = "Open Interactions",
                OpenPage = "Feedback & Inquiries",
                ValueHeader = "Interactions",
                TableTitle = "Interactions that are not resolved yet",
                FilterColumns = new[] { "Type", "Status", "Customer" }
            };
            x.TableColumns = new List<string> { "Customer", "Type", "Subject", "Status", "Logged by" };
            x.TableRows = list.OrderBy(i => KindOf(i) == "Complaint" ? 0 : 1)
                              .ThenBy(i => NameFor(names, i.CustomerId, i.CustomerName))
                              .Select(i => new List<string>
                              {
                                  NameFor(names, i.CustomerId, i.CustomerName),
                                  KindOf(i),
                                  OneLine(i.Subject, 70),
                                  TextUtil.Humanize(i.Status.ToString()),
                                  i.LoggedByName ?? ""
                              }).ToList();
            DropEmptyColumns(x.TableColumns, x.TableRows);

            x.Rows.Add(new[] { "Complaints", complaints.ToString() });
            x.Rows.Add(new[] { "Inquiries", inquiries.ToString() });
            x.Rows.Add(new[] { "Feedback", feedback.ToString() });
            x.Rows.Add(new[] { "Not picked up yet", notPicked.ToString() });
            x.Rows.Add(new[] { "In progress", inProgress.ToString() });

            card = NewCard("Customer care", "Open interactions by type", list.Count.ToString(), "unresolved",
                           new[] { "Complaints", "Inquiries", "Feedback" },
                           new[] { (double)complaints, inquiries, feedback },
                           new[] { complaints.ToString(), inquiries.ToString(), feedback.ToString() },
                           new[] { KpiRed, Theme.Base, KpiPurple });

            if (list.Count == 0)
            {
                x.Short = "No open interactions.";
                x.Detail.Add("Every inquiry, complaint and feedback has been resolved.");
                return x;
            }

            x.Short = list.Count + " unresolved" + (complaints > 0 ? ", " + CountOf(complaints, "complaint", "complaints") : "") + "; " + notPicked + " not picked up yet.";
            x.Detail.Add(CountOf(list.Count, "interaction is", "interactions are") + " not resolved: " + CountOf(complaints, "complaint", "complaints") + ", "
                         + CountOf(inquiries, "inquiry", "inquiries") + " and " + feedback + " feedback. " + notPicked + " still Open and " + inProgress + " in progress.");
            var busiest = list.GroupBy(i => NameFor(names, i.CustomerId, i.CustomerName)).Where(g => g.Key.Length > 0)
                              .OrderByDescending(g => g.Count()).FirstOrDefault();
            if (busiest != null && busiest.Count() > 1)
                x.Detail.Add(busiest.Key + " has the most unresolved items (" + busiest.Count() + ").");
            if (complaints > 0)
                x.Detail.Add("Unresolved complaints are the clearest sign a customer may leave. Resolve these first.");
            return x;
        }

        // ---------- Contracts Expiring ----------
        private static ChartInsight KpiContracts(DashboardView d, out ChartCard card)
        {
            var list = (d.Contracts ?? new List<Contract>()).OrderBy(c => c.ExpiryDate).ToList();
            var names = CustomerNames(d);
            DateTime today = DateTime.Today;

            // what each customer's Active retainers bring in a month (the fee minus any promotion)
            var monthly = new Dictionary<int, decimal>();
            foreach (Retainer r in d.ActiveRetainers ?? new List<Retainer>())
            {
                decimal net = Math.Round(Convert.ToDecimal(r.MonthlyFee) * (1 - Convert.ToDecimal(r.PercentOff) / 100m), 2);
                decimal have;
                monthly.TryGetValue(r.CustomerId, out have);
                monthly[r.CustomerId] = have + net;
            }

            Func<Contract, int> left = c => (c.ExpiryDate.Date - today).Days;
            int week = list.Count(c => left(c) <= 7);
            int fortnight = list.Count(c => left(c) > 7 && left(c) <= 14);
            int month = list.Count(c => left(c) > 14);
            decimal atStake = list.Select(c => c.CustomerId).Distinct().Sum(id => { decimal m; return monthly.TryGetValue(id, out m) ? m : 0m; });

            var x = new ChartInsight
            {
                Title = "Contracts Expiring",
                OpenPage = "Retainers & Contracts",
                ValueHeader = "Value",
                TableTitle = "Active contracts ending in the next 30 days",
                FilterColumns = new[] { "Urgency" }
            };
            x.TableColumns = new List<string> { "Customer", "Version", "Signed", "Expires", "Days left", "Monthly (PHP)", "Urgency" };
            x.TableRows = list.Select(c =>
            {
                decimal m;
                int days = left(c);
                return new List<string>
                {
                    NameFor(names, c.CustomerId, c.CustomerName),
                    "v" + c.Version,
                    c.SignedDate.ToString("MMM d, yyyy"),
                    c.ExpiryDate.ToString("MMM d, yyyy"),
                    days.ToString(),
                    monthly.TryGetValue(c.CustomerId, out m) && m > 0 ? m.ToString("N2") : "",
                    days <= 7 ? "This week" : days <= 14 ? "Within 2 weeks" : "Later"
                };
            }).ToList();
            DropEmptyColumns(x.TableColumns, x.TableRows);

            x.Rows.Add(new[] { "Within 7 days", week.ToString() });
            x.Rows.Add(new[] { "8 to 14 days", fortnight.ToString() });
            x.Rows.Add(new[] { "15 to 30 days", month.ToString() });
            x.Rows.Add(new[] { "Monthly fees involved", Php(atStake) });

            card = NewCard("Contracts", "Expiring contracts by time left", list.Count.ToString(), list.Count == 1 ? "contract" : "contracts",
                           new[] { "Within 7 days", "8 to 14 days", "15 to 30 days" },
                           new[] { (double)week, fortnight, month },
                           new[] { week.ToString(), fortnight.ToString(), month.ToString() },
                           new[] { KpiRed, KpiAmber, Theme.Base });

            if (list.Count == 0)
            {
                x.Short = "No contract ends in the next 30 days.";
                x.Detail.Add("Every active contract runs beyond the next 30 days.");
                return x;
            }

            Contract next = list[0];
            string nextName = NameFor(names, next.CustomerId, next.CustomerName);
            x.Short = "Next to end: " + nextName + " in " + Days(Math.Max(left(next), 0)) + (atStake > 0 ? "; " + Php(atStake) + " a month is tied to these." : ".");
            x.Detail.Add(CountOf(list.Count, "contract ends", "contracts end") + " within 30 days. The first is " + nextName + " on " + next.ExpiryDate.ToString("MMM d") + ".");
            if (week > 0)
                x.Detail.Add(CountOf(week, "ends", "end") + " within a week. Reach out now to renew before the customer lapses.");
            else
                x.Detail.Add("None ends this week, so there is time to prepare renewals.");
            if (atStake > 0)
                x.Detail.Add("These customers' retainers bring in " + Php(atStake) + " a month. Renewing them keeps that revenue. A renewal is a new contract version, made in Retainers & Contracts.");
            return x;
        }

        // Customers by status
        public static ChartInsight Portfolio(DashboardView d)
        {
            var list = d.CustomerStatuses ?? new List<LabelCount>();
            var x = new ChartInsight
            {
                Title = "Customers by status",
                OpenPage = "Customers",
                ValueHeader = "Customers",
                TableTitle = "All customers",
                ReportKind = "customers",
                FilterColumns = new[] { "Status", "Branch", "Manager" },
                From = DateTime.Today.AddYears(-10),
                To = DateTime.Today
            };
            int total = list.Sum(s => s.Count);
            foreach (LabelCount s in list) x.Rows.Add(new[] { s.Label, s.Count + "  (" + Percent(s.Count, total) + ")" });

            if (total == 0)
            {
                x.Short = "No customers yet.";
                x.Detail.Add("Add customers to see how healthy the portfolio is.");
                return x;
            }

            int active = list.Where(s => s.Label == "Active").Sum(s => s.Count);
            int atRisk = list.Where(s => s.Label == "Paused" || s.Label == "Churned").Sum(s => s.Count);
            int prospects = list.Where(s => s.Label == "Prospect").Sum(s => s.Count);
            x.Short = Percent(active, total) + " of customers are Active (" + active + " of " + total + ").";
            x.Detail.Add(active + " of " + total + " customers are Active (" + Percent(active, total) + "). " + prospects + " are prospects waiting to sign.");
            if (atRisk > 0)
                x.Detail.Add(atRisk + (atRisk == 1 ? " customer is" : " customers are") + " Paused or Churned (" + Percent(atRisk, total) + "). Worth a follow-up to win them back.");
            else
                x.Detail.Add("Nobody is paused or churned right now.");
            return x;
        }
    }
}