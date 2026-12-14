using System;
using System.Collections.Generic;
using System.Linq;
using MomentumCRM.domain.entities;
using MomentumCRM.Models;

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