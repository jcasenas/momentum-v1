using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using MomentumCRM.domain.entities;
using MomentumCRM.Models;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Helpers
{
    // What each Overview card says about its data, for the card's insight line and its detail window
    public static class PlatformInsights
    {
        private static string Php(decimal v)
        {
            if (v >= 1000000) return "PHP " + (v / 1000000).ToString("0.#") + "M";
            if (v >= 1000) return "PHP " + (v / 1000).ToString("0.#") + "K";
            return "PHP " + v.ToString("0");
        }

        private static string Pct(double part, double whole)
        {
            return whole <= 0 ? "0%" : (part * 100 / whole).ToString("0") + "%";
        }

        private static string Days(int n)
        {
            return n == 1 ? "1 day" : n + " days";
        }

        private static readonly Color Amber = ColorTranslator.FromHtml("#F0A23C");
        private static readonly Color Red = ColorTranslator.FromHtml("#E0525E");
        private static readonly Color Purple = ColorTranslator.FromHtml("#8E5BD1");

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

        private static List<string> SubscriptionColumns()
        {
            return new List<string> { "Agency", "Plan", "Monthly fee (PHP)", "Ends", "Days left" };
        }

        private static List<string> SubscriptionRow(CompanySubscription s)
        {
            return new List<string> { s.AgencyName ?? "", s.PlanName ?? "", s.MonthlyFee.ToString("N2"), s.EndDate.ToString("yyyy-MM-dd"), s.DaysLeft.ToString() };
        }

        // The four KPI cards at the top: index 0 Agencies, 1 Active Subscriptions, 2 Ending in 30 Days, 3 Monthly Recurring Revenue.
        // Built only from the agency and subscription lists the Overview already loaded (Master data, never tenant data).
        public static ChartInsight Kpi(int index, List<Company> agencies, List<CompanySubscription> live, List<CompanySubscription> ending, out ChartCard card)
        {
            switch (index)
            {
                case 0: return KpiAgencies(agencies, live, out card);
                case 1: return KpiActive(agencies, live, out card);
                case 2: return KpiEnding(live, ending, out card);
                default: return KpiRevenue(live, ending, out card);
            }
        }

        private static ChartInsight KpiAgencies(List<Company> agencies, List<CompanySubscription> live, out ChartCard card)
        {
            var x = new ChartInsight { Title = "Agencies", OpenPage = "User Management", ValueHeader = "Agencies", TableTitle = "All agencies" };
            var planOf = new Dictionary<string, string>();
            foreach (CompanySubscription s in live) planOf[s.AgencyName ?? ""] = s.PlanName ?? "";

            x.TableColumns = new List<string> { "Agency", "Status", "Plan", "Users used", "Users allowed" };
            x.TableRows = agencies.OrderBy(a => a.IsActive ? 1 : 0).ThenBy(a => a.CompanyName).Select(a =>
            {
                string plan;
                return new List<string>
                {
                    a.CompanyName ?? "", a.IsActive ? "Active" : "Suspended",
                    planOf.TryGetValue(a.CompanyName ?? "", out plan) ? plan : "No active plan",
                    a.UsersUsed.HasValue ? a.UsersUsed.Value.ToString() : "n/a",
                    a.MaxUsers > 0 ? a.MaxUsers.ToString() : "n/a"
                };
            }).ToList();

            int total = agencies.Count;
            int suspended = agencies.Count(a => !a.IsActive);
            int active = total - suspended;
            int noPlan = agencies.Count(a => a.IsActive && !planOf.ContainsKey(a.CompanyName ?? ""));
            x.Rows.Add(new[] { "Active", active + "  (" + Pct(active, total) + ")" });
            x.Rows.Add(new[] { "Suspended", suspended + "  (" + Pct(suspended, total) + ")" });
            x.Rows.Add(new[] { "Active but no running plan", noPlan.ToString() });

            card = NewCard("Platform", "Agencies on Momentum", total.ToString(), total == 1 ? "agency" : "agencies",
                           new[] { "Active", "Suspended", "Active, no running plan" },
                           new[] { (double)active, suspended, noPlan },
                           new[] { active.ToString(), suspended.ToString(), noPlan.ToString() },
                           new[] { Theme.GreenText, Red, Amber });

            if (total == 0)
            {
                x.Short = "No agencies yet.";
                x.Detail.Add("Add an agency to start the platform.");
                return x;
            }
            x.Short = total + (total == 1 ? " agency: " : " agencies: ") + active + " active" + (suspended > 0 ? ", " + suspended + " suspended." : ".");
            x.Detail.Add(active + " of " + total + " agencies are active (" + Pct(active, total) + "). " + (suspended > 0 ? suspended + " suspended: nobody in them can log in until you activate them." : "None is suspended."));
            if (noPlan > 0) x.Detail.Add(noPlan + (noPlan == 1 ? " active agency has" : " active agencies have") + " no subscription in force. Check them in Subscriptions.");
            return x;
        }

        private static ChartInsight KpiActive(List<Company> agencies, List<CompanySubscription> live, out ChartCard card)
        {
            var x = new ChartInsight { Title = "Active Subscriptions", OpenPage = "Subscriptions", ValueHeader = "Agencies", TableTitle = "Active subscriptions" };
            x.TableColumns = SubscriptionColumns();
            x.TableRows = live.OrderBy(s => s.PlanName).ThenBy(s => s.AgencyName).Select(SubscriptionRow).ToList();

            var groups = live.GroupBy(s => s.PlanName ?? "").OrderByDescending(g => g.Count()).ToList();
            foreach (var g in groups) x.Rows.Add(new[] { g.Key, g.Count() + "  (" + Php(g.Sum(s => s.MonthlyFee)) + ")" });

            Color[] palette = { Theme.Base, Purple, Theme.GreenText, Amber, Red };
            card = NewCard("Subscriptions", "Active subscriptions by plan", live.Count.ToString(), live.Count == 1 ? "subscription" : "subscriptions",
                           groups.Select(g => g.Key).ToArray(),
                           groups.Select(g => (double)g.Count()).ToArray(),
                           groups.Select(g => g.Count() + "  (" + Pct(g.Count(), live.Count) + ")").ToArray(),
                           palette);

            if (live.Count == 0)
            {
                x.Short = "No agency has an active subscription.";
                x.Detail.Add("Once an agency subscribes, it appears here.");
                return x;
            }
            int uncovered = agencies.Count(a => a.IsActive && !live.Any(s => s.AgencyName == a.CompanyName));
            x.Short = live.Count + " of " + agencies.Count + " agencies have a subscription in force.";
            x.Detail.Add(live.Count + " subscriptions are active and bring in " + Php(live.Sum(s => s.MonthlyFee)) + " a month. " + groups[0].Key + " is the most used plan (" + groups[0].Count() + ").");
            x.Detail.Add(uncovered > 0 ? uncovered + (uncovered == 1 ? " active agency has" : " active agencies have") + " no subscription in force. They are the first to follow up."
                                       : "Every active agency has a subscription in force.");
            return x;
        }

        private static ChartInsight KpiEnding(List<CompanySubscription> live, List<CompanySubscription> ending, out ChartCard card)
        {
            var x = new ChartInsight { Title = "Ending in 30 Days", OpenPage = "Subscriptions", ValueHeader = "Ends", TableTitle = "Subscriptions ending within 30 days" };
            x.TableColumns = SubscriptionColumns();
            x.TableRows = ending.OrderBy(s => s.EndDate).Select(SubscriptionRow).ToList();

            int week = ending.Count(s => s.DaysLeft <= 7);
            int two = ending.Count(s => s.DaysLeft > 7 && s.DaysLeft <= 14);
            int rest = ending.Count - week - two;
            x.Rows.Add(new[] { "Within 7 days", week.ToString() });
            x.Rows.Add(new[] { "8 to 14 days", two.ToString() });
            x.Rows.Add(new[] { "15 to 30 days", rest.ToString() });

            card = NewCard("Renewals", "Subscriptions ending soon", ending.Count.ToString(), ending.Count == 1 ? "subscription" : "subscriptions",
                           new[] { "Within 7 days", "8 to 14 days", "15 to 30 days" },
                           new[] { (double)week, two, rest },
                           new[] { week.ToString(), two.ToString(), rest.ToString() },
                           new[] { Red, Amber, Theme.Base });

            if (ending.Count == 0)
            {
                x.Short = "No subscription ends in the next 30 days.";
                x.Detail.Add("Every active subscription runs beyond the next 30 days.");
                return x;
            }
            CompanySubscription next = ending.OrderBy(s => s.EndDate).First();
            x.Short = "Next to end: " + next.AgencyName + " in " + Days(next.DaysLeft) + ".";
            x.Detail.Add(ending.Count + " of " + live.Count + " active subscriptions (" + Pct(ending.Count, live.Count) + ") end within 30 days, worth " + Php(ending.Sum(s => s.MonthlyFee)) + " a month.");
            x.Detail.Add(week > 0 ? week + " end within a week. Renew them in Subscriptions before those agencies lose access." : "None ends this week, so there is time to renew.");
            return x;
        }

        private static ChartInsight KpiRevenue(List<CompanySubscription> live, List<CompanySubscription> ending, out ChartCard card)
        {
            var x = new ChartInsight { Title = "Monthly Recurring Revenue", OpenPage = "Subscriptions", ValueHeader = "Per month", TableTitle = "Monthly fee by agency" };
            decimal mrr = live.Sum(s => s.MonthlyFee);
            x.TableColumns = new List<string> { "Agency", "Plan", "Monthly fee (PHP)", "Share of revenue" };
            x.TableRows = live.OrderByDescending(s => s.MonthlyFee).ThenBy(s => s.AgencyName).Select(s => new List<string>
                { s.AgencyName ?? "", s.PlanName ?? "", s.MonthlyFee.ToString("N2"), Pct((double)s.MonthlyFee, (double)mrr) }).ToList();

            var groups = live.GroupBy(s => s.PlanName ?? "").OrderByDescending(g => g.Sum(s => s.MonthlyFee)).ToList();
            foreach (var g in groups) x.Rows.Add(new[] { g.Key, Php(g.Sum(s => s.MonthlyFee)) + "  (" + Pct((double)g.Sum(s => s.MonthlyFee), (double)mrr) + ")" });

            Color[] palette = { Purple, Theme.Base, Theme.GreenText, Amber, Red };
            card = NewCard("Revenue", "Monthly revenue by plan", Php(mrr), "a month",
                           groups.Select(g => g.Key).ToArray(),
                           groups.Select(g => (double)g.Sum(s => s.MonthlyFee)).ToArray(),
                           groups.Select(g => Php(g.Sum(s => s.MonthlyFee))).ToArray(),
                           palette);

            if (live.Count == 0)
            {
                x.Short = "No revenue yet.";
                x.Detail.Add("Revenue appears once an agency has an active subscription.");
                return x;
            }
            decimal atRisk = ending.Sum(s => s.MonthlyFee);
            x.Short = Php(mrr) + " a month from " + live.Count + (live.Count == 1 ? " agency." : " agencies.");
            x.Detail.Add("Each agency pays " + Php(mrr / live.Count) + " a month on average. " + groups[0].Key + " brings in the most (" + Php(groups[0].Sum(s => s.MonthlyFee)) + ", " + Pct((double)groups[0].Sum(s => s.MonthlyFee), (double)mrr) + ").");
            x.Detail.Add(atRisk > 0 ? Php(atRisk) + " a month (" + Pct((double)atRisk, (double)mrr) + ") comes from subscriptions ending within 30 days. Renewing them protects this number."
                                    : "No revenue is due to lapse in the next 30 days.");
            return x;
        }

        // Active subscriptions by plan, with the revenue each plan brings
        public static ChartInsight Plans(List<CompanySubscription> live)
        {
            var x = new ChartInsight { Title = "Active agencies by plan", OpenPage = "Subscriptions", ValueHeader = "Agencies", TableTitle = "Active subscriptions" };
            x.TableColumns = new List<string> { "Agency", "Plan", "Monthly fee (PHP)", "Ends", "Days left" };
            x.TableRows = live.OrderBy(s => s.PlanName).ThenBy(s => s.AgencyName).Select(s => new List<string>
                { s.AgencyName ?? "", s.PlanName ?? "", s.MonthlyFee.ToString("N2"), s.EndDate.ToString("yyyy-MM-dd"), s.DaysLeft.ToString() }).ToList();
            decimal mrr = live.Sum(s => s.MonthlyFee);
            var groups = live.GroupBy(s => s.PlanName).OrderByDescending(g => g.Count()).ToList();
            foreach (var g in groups)
                x.Rows.Add(new[] { g.Key, g.Count() + "  (" + Php(g.Sum(s => s.MonthlyFee)) + ")" });

            if (live.Count == 0)
            {
                x.Short = "No agency has an active subscription yet.";
                x.Detail.Add("Once agencies subscribe to a plan, this shows how they are split across plans.");
                return x;
            }

            var top = groups[0];
            var richest = groups.OrderByDescending(g => g.Sum(s => s.MonthlyFee)).First();
            x.Short = top.Key + " is the most used plan: " + top.Count() + " of " + live.Count + " agencies.";
            x.Detail.Add(live.Count + " agencies pay " + Php(mrr) + " a month in total. " + top.Key + " has the most agencies (" + top.Count() + ", " + Pct(top.Count(), live.Count) + ").");
            x.Detail.Add(richest.Key + " brings in the most: " + Php(richest.Sum(s => s.MonthlyFee)) + " a month (" + Pct((double)richest.Sum(s => s.MonthlyFee), (double)mrr) + " of revenue).");
            if (groups.Count == 1) x.Detail.Add("Every agency is on one plan. A higher tier is worth offering to the busiest ones.");
            return x;
        }

        // How full each agency's user allowance is
        public static ChartInsight Seats(List<Company> agencies)
        {
            var x = new ChartInsight { Title = "Seats used by each agency", OpenPage = "User Management", ValueHeader = "Users", TableTitle = "Agencies and their seats" };
            x.TableColumns = new List<string> { "Agency", "Status", "Users used", "Users allowed", "Seats used" };
            x.TableRows = agencies.OrderByDescending(a => a.UsersUsed.HasValue && a.MaxUsers > 0 ? (double)a.UsersUsed.Value / a.MaxUsers : -1).Select(a => new List<string>
                { a.CompanyName ?? "", a.IsActive ? "Active" : "Suspended", a.UsersUsed.HasValue ? a.UsersUsed.Value.ToString() : "n/a",
                  a.MaxUsers > 0 ? a.MaxUsers.ToString() : "n/a", a.UsersUsed.HasValue && a.MaxUsers > 0 ? Pct(a.UsersUsed.Value, a.MaxUsers) : "n/a" }).ToList();
            var used = agencies.Where(a => a.UsersUsed.HasValue && a.MaxUsers > 0)
                               .OrderByDescending(a => (double)a.UsersUsed.Value / a.MaxUsers).ToList();
            foreach (Company a in used)
                x.Rows.Add(new[] { a.CompanyName, a.UsersUsed.Value + " of " + a.MaxUsers + "  (" + Pct(a.UsersUsed.Value, a.MaxUsers) + ")" });

            int unreachable = agencies.Count(a => !a.UsersUsed.HasValue);
            if (used.Count == 0)
            {
                x.Short = "No usage figures yet.";
                x.Detail.Add("Usage appears once an agency's database can be reached and it has a plan.");
                return x;
            }

            Company fullest = used[0];
            var nearFull = used.Where(a => (double)a.UsersUsed.Value / a.MaxUsers >= 0.8).ToList();
            x.Short = fullest.CompanyName + " is the fullest at " + Pct(fullest.UsersUsed.Value, fullest.MaxUsers) + " of its seats.";
            x.Detail.Add(used.Sum(a => a.UsersUsed.Value) + " users across " + used.Count + " agencies. " + fullest.CompanyName + " uses " + fullest.UsersUsed.Value + " of " + fullest.MaxUsers + ".");
            if (nearFull.Count > 0)
                x.Detail.Add(nearFull.Count + (nearFull.Count == 1 ? " agency is" : " agencies are") + " at 80% or more (" + string.Join(", ", nearFull.Select(a => a.CompanyName)) + "). They may soon need a bigger plan.");
            else
                x.Detail.Add("No agency is close to its limit.");
            if (unreachable > 0) x.Detail.Add(unreachable + (unreachable == 1 ? " agency's" : " agencies'") + " database could not be reached, so it is not counted here.");
            return x;
        }

        // Subscriptions about to end
        public static ChartInsight Renewals(List<CompanySubscription> endingSoon)
        {
            var x = new ChartInsight { Title = "Ending within 30 days", OpenPage = "Subscriptions", ValueHeader = "Ends", TableTitle = "Subscriptions ending within 30 days" };
            x.TableColumns = new List<string> { "Agency", "Plan", "Monthly fee (PHP)", "Ends", "Days left" };
            x.TableRows = endingSoon.OrderBy(s => s.EndDate).Select(s => new List<string>
                { s.AgencyName ?? "", s.PlanName ?? "", s.MonthlyFee.ToString("N2"), s.EndDate.ToString("yyyy-MM-dd"), s.DaysLeft.ToString() }).ToList();
            foreach (CompanySubscription s in endingSoon.OrderBy(s => s.EndDate))
                x.Rows.Add(new[] { s.AgencyName, s.EndDate.ToString("MMM d") + "  (" + Days(s.DaysLeft) + ")" });

            if (endingSoon.Count == 0)
            {
                x.Short = "No subscription ends in the next 30 days.";
                x.Detail.Add("Every active subscription runs beyond the next 30 days.");
                return x;
            }

            CompanySubscription next = endingSoon.OrderBy(s => s.EndDate).First();
            int urgent = endingSoon.Count(s => s.DaysLeft <= 7);
            x.Short = "Next to end: " + next.AgencyName + " in " + Days(next.DaysLeft) + ".";
            x.Detail.Add(endingSoon.Count + (endingSoon.Count == 1 ? " subscription ends" : " subscriptions end") + " within 30 days, worth " + Php(endingSoon.Sum(s => s.MonthlyFee)) + " a month.");
            x.Detail.Add(urgent > 0 ? urgent + " end within a week. Renew them in Subscriptions before those agencies lose access."
                                    : "None ends this week, so there is time to renew.");
            return x;
        }

        // Active and suspended agencies
        public static ChartInsight Status(List<Company> agencies)
        {
            var x = new ChartInsight { Title = "Active and suspended", OpenPage = "User Management", ValueHeader = "Agencies", TableTitle = "All agencies" };
            x.TableColumns = new List<string> { "Agency", "Status" };
            x.TableRows = agencies.OrderBy(a => a.IsActive).ThenBy(a => a.CompanyName).Select(a => new List<string> { a.CompanyName ?? "", a.IsActive ? "Active" : "Suspended" }).ToList();
            int total = agencies.Count;
            var suspended = agencies.Where(a => !a.IsActive).ToList();
            x.Rows.Add(new[] { "Active", (total - suspended.Count) + "  (" + Pct(total - suspended.Count, total) + ")" });
            x.Rows.Add(new[] { "Suspended", suspended.Count + "  (" + Pct(suspended.Count, total) + ")" });

            if (total == 0)
            {
                x.Short = "No agencies yet.";
                x.Detail.Add("Add an agency to see how many are active.");
                return x;
            }

            x.Short = (total - suspended.Count) + " of " + total + " agencies are active" + (suspended.Count > 0 ? ", " + suspended.Count + " suspended." : ".");
            x.Detail.Add((total - suspended.Count) + " of " + total + " agencies are active (" + Pct(total - suspended.Count, total) + ").");
            x.Detail.Add(suspended.Count > 0
                ? "Suspended: " + string.Join(", ", suspended.Select(a => a.CompanyName)) + ". Nobody in them can log in until you activate them."
                : "No agency is suspended.");
            return x;
        }
    }
}