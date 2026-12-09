using MomentumCRM.domain.entities;

namespace MomentumCRM.api.services
{
    // Works out which payments are late. Pure arithmetic, so it is easy to test.
    //  - A month's payment is due on the 1st (on the start date for a retainer's first month).
    //  - A payment by the customer for that month on any of their retainers counts.
    //  - Only the oldest unpaid month of each retainer is reported, and only the last few months are looked at.
    public static class OverdueCalculator
    {
        public const int LookbackMonths = 3;

        public class Item
        {
            public Retainer Retainer = null!;
            public DateTime ForMonth;
            public DateTime DueDate;
            public int DaysOverdue;
        }

        // paid holds (CustomerId, first day of the month) for every payment that is not voided
        public static List<Item> Find(IEnumerable<Retainer> retainers, HashSet<(int CustomerId, DateTime Month)> paid, DateTime today)
        {
            var items = new List<Item>();
            DateTime thisMonth = new DateTime(today.Year, today.Month, 1);
            DateTime earliest = thisMonth.AddMonths(-LookbackMonths);

            foreach (Retainer r in retainers)
            {
                DateTime start = r.StartDate.Date;
                DateTime startMonth = new DateTime(start.Year, start.Month, 1);
                DateTime first = startMonth > earliest ? startMonth : earliest;
                DateTime? endMonth = r.EndDate.HasValue ? new DateTime(r.EndDate.Value.Year, r.EndDate.Value.Month, 1) : (DateTime?)null;

                for (DateTime m = first; m <= thisMonth; m = m.AddMonths(1))
                {
                    if (endMonth.HasValue && m > endMonth.Value) break;

                    DateTime due = m == startMonth ? start : m;
                    if (due >= today) continue;                                  // not due yet
                    if (paid.Contains((r.CustomerId, m))) continue;              // paid

                    items.Add(new Item { Retainer = r, ForMonth = m, DueDate = due, DaysOverdue = (today - due).Days });
                    break;                                                       // the oldest unpaid month is enough
                }
            }
            return items;
        }
    }
}
