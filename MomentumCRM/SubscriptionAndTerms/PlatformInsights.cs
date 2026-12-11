using System;
using System.Collections.Generic;
using System.Linq;
using MomentumCRM.domain.entities;
using MomentumCRM.Models;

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
            var x = new ChartInsight { Title = "Seats used by each agency", OpenPage = "Agencies", ValueHeader = "Users", TableTitle = "Agencies and their seats" };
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
            var x = new ChartInsight { Title = "Active and suspended", OpenPage = "Agencies", ValueHeader = "Agencies", TableTitle = "All agencies" };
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