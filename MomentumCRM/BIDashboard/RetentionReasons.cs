using System;
using System.Collections.Generic;
using System.Linq;
using MomentumCRM.domain.entities;
using MomentumCRM.Models;

namespace MomentumCRM.Helpers
{
    // Writes the reason for each at-risk customer from that customer's own data: what they owe and how late,
    // when their contract ends, whether they are Paused, unresolved complaints, when they last paid, what the retainer is worth.
    // The Business Intelligence charts find the customers; this text says why each one is on the list.
    public static class RetentionReasons
    {
        // widerNet false (Payment Lapse): customers with an overdue payment.
        // widerNet true (Revenue vs Target): also customers whose contract ends within 30 days and Paused customers.
        // context: one closing sentence about the chart itself (or null)
        public static Dictionary<int, string> Build(DashboardView v, List<Payment> overdue, bool widerNet, string context)
        {
            var overdueBy = new Dictionary<int, List<Payment>>();
            foreach (Payment p in overdue)
            {
                int customerId = Convert.ToInt32(p.CustomerId);
                if (customerId == 0) continue;
                List<Payment> list;
                if (!overdueBy.TryGetValue(customerId, out list)) { list = new List<Payment>(); overdueBy[customerId] = list; }
                list.Add(p);
            }

            var ending = v.ExpiringAll.Where(c => c.CustomerId != 0)
                          .GroupBy(c => c.CustomerId)
                          .ToDictionary(g => g.Key, g => g.OrderBy(c => c.DaysLeft).First());

            var ids = new HashSet<int>(overdueBy.Keys);
            if (widerNet)
            {
                foreach (int id in ending.Keys) ids.Add(id);
                foreach (int id in v.PausedCustomers) ids.Add(id);
            }

            var result = new Dictionary<int, string>();
            foreach (int id in ids) result[id] = Describe(v, id, overdueBy, ending, context);
            return result;
        }

        private static string Describe(DashboardView v, int customerId, Dictionary<int, List<Payment>> overdueBy,
                                       Dictionary<int, ExpiringContract> ending, string context)
        {
            var parts = new List<string>();
            int signals = 0;
            bool severe = false;

            List<Payment> late;
            if (overdueBy.TryGetValue(customerId, out late))
            {
                Payment oldest = late.OrderByDescending(p => p.DaysOverdue).First();
                string stage = oldest.Stage == "Terminate" || oldest.Stage == "Pause" || oldest.Stage == "Reminder"
                    ? oldest.Stage.ToLower() + " stage" : "within grace";
                string text = "PHP " + oldest.Amount.ToString("N2") + " for " + oldest.ForMonth.ToString("MMMM yyyy") + " is "
                              + oldest.DaysOverdue + (oldest.DaysOverdue == 1 ? " day" : " days") + " overdue (" + stage + ")";
                if (late.Count > 1) text += " and " + (late.Count - 1) + " more unpaid " + (late.Count - 1 == 1 ? "month" : "months");
                parts.Add(text);
                signals++;
                if (oldest.Stage == "Terminate" || oldest.Stage == "Pause") severe = true;
            }

            ExpiringContract contract;
            if (ending.TryGetValue(customerId, out contract))
            {
                parts.Add("contract ends " + contract.ExpiryDate.ToString("MMM d") + " (" + (contract.DaysLeft == 1 ? "1 day" : contract.DaysLeft + " days") + ")");
                signals++;
                if (contract.DaysLeft <= 7) severe = true;
            }

            if (v.PausedCustomers.Contains(customerId))
            {
                parts.Add("customer is Paused");
                signals++;
                severe = true;
            }

            int complaints;
            if (v.ComplaintsByCustomer.TryGetValue(customerId, out complaints) && complaints > 0)
            {
                parts.Add(complaints + (complaints == 1 ? " unresolved complaint" : " unresolved complaints"));
                signals++;
            }

            Retainer retainer = v.ActiveRetainers.FirstOrDefault(r => r.CustomerId == customerId);
            if (retainer != null)
            {
                var paid = v.PaidPayments.Where(p => p.RetainerId == retainer.RetainerId).ToList();
                DateTime windowStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-5);
                if (paid.Count > 0) parts.Add("last paid month: " + paid.Max(p => p.ForMonth).ToString("MMMM yyyy"));
                else parts.Add(retainer.StartDate >= windowStart ? "no payment recorded since the retainer started" : "no payment recorded in the last 6 months");
            }

            string level = severe || signals >= 3 ? "High risk" : "Medium risk";
            string reason = level + ": " + string.Join("; ", parts) + ".";
            if (retainer != null)
            {
                decimal fee = Math.Round(Convert.ToDecimal(retainer.MonthlyFee) * (1 - Convert.ToDecimal(retainer.PercentOff) / 100m), 2);
                reason += " Retainer is worth PHP " + fee.ToString("N2") + " a month.";
            }
            if (!string.IsNullOrEmpty(context)) reason += " " + context;

            // the offer's reason is saved with a 300 character limit
            return reason.Length > 300 ? reason.Substring(0, 297) + "..." : reason;
        }
    }
}