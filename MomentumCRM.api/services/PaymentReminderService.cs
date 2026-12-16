using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.services
{
    // Emails the customer about an overdue payment and logs every attempt in PaymentReminders.
    //  - The daily check sends the reminder when a payment reaches the policy's reminder day (7 by default), and one follow-up
    //    a week later while it is still before the pause. It never sends the paused or terminated emails by itself.
    //  - The Notifications controller sends the paused or terminated email when the Admin approves the pause or the termination.
    //  - The Payments controller sends one when an Admin or Manager presses Remind.
    // A failed email never undoes anything: it is logged, and Remind can send it again.
    public class PaymentReminderService
    {
        public const int FollowUpAfterDays = 7;

        private readonly TenantCrmDbContext _ctx;
        private readonly BrevoEmailSender _email;

        public PaymentReminderService(TenantCrmDbContext ctx, BrevoEmailSender email)
        {
            _ctx = ctx;
            _email = email;
        }

        // The latest email of this stage that really went out (used to stop the same email being sent twice in a row)
        public PaymentReminder? LastSent(int retainerId, DateTime forMonth, ReminderStage stage)
        {
            return _ctx.PaymentReminders.AsNoTracking()
                .Where(x => x.RetainerId == retainerId && x.ForMonth == forMonth && x.Stage == stage && x.IsSent)
                .OrderByDescending(x => x.SentAt)
                .FirstOrDefault();
        }

        // Null when the email was sent, otherwise why not. The attempt is logged either way.
        public async Task<string?> SendAsync(int retainerId, DateTime forMonth, ReminderStage stage, int? sentById, string agencyName)
        {
            var retainer = _ctx.Retainers.AsNoTracking()
                .Include(r => r.Customer).Include(r => r.Tier).Include(r => r.Promotion)
                .FirstOrDefault(r => r.RetainerId == retainerId);
            if (retainer == null) return "The retainer was not found.";
            return await SendAsync(retainer, forMonth, stage, sentById, agencyName);
        }

        public async Task<string?> SendAsync(Retainer retainer, DateTime forMonth, ReminderStage stage, int? sentById, string agencyName)
        {
            Customer? customer = retainer.Customer;
            if (customer == null) return "The customer was not found.";

            PaymentPolicy policy = new LapseService(_ctx).GetPolicy();
            DateTime start = retainer.StartDate.Date;
            DateTime due = forMonth == new DateTime(start.Year, start.Month, 1) ? start : forMonth;   // a first month is due on the start date
            int days = Math.Max(0, (DateTime.Today - due).Days);

            string to = (customer.Email ?? "").Trim();
            string? error;
            if (!to.Contains('@'))
            {
                error = customer.Name + " has no email address on record.";
            }
            else
            {
                var mail = PaymentEmails.Build(stage, agencyName, customer.Name, forMonth, LapseService.Expected(retainer), due, days, policy);
                error = await _email.SendAsync(to, customer.Name, mail.Subject, mail.Html);
            }

            if (error != null && error.Length > 300) error = error.Substring(0, 300);
            _ctx.PaymentReminders.Add(new PaymentReminder
            {
                RetainerId = retainer.RetainerId,
                CustomerId = retainer.CustomerId,
                ForMonth = forMonth,
                Stage = stage,
                DaysOverdue = days,
                SentToEmail = to.Contains('@') ? (to.Length > 150 ? to.Substring(0, 150) : to) : null,
                IsSent = error == null,
                Error = error,
                SentAt = DateTime.UtcNow,
                SentById = sentById
            });
            _ctx.SaveChanges();
            return error;
        }

        // The daily check's part: the reminder at the policy's reminder day, and one follow-up a week later.
        // Only Active retainers still before the pause stage. A reminder that was tried once is not retried here
        // (Remind can), so a customer is never emailed every few hours. Returns how many were attempted.
        public async Task<int> RunAutoAsync(string agencyName)
        {
            if (!_email.IsConfigured) return 0;

            var lapse = new LapseService(_ctx);
            PaymentPolicy policy = lapse.GetPolicy();
            var items = lapse.FindOverdue(null, null);

            DateTime earliest = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-OverdueCalculator.LookbackMonths);
            var logs = _ctx.PaymentReminders.AsNoTracking()
                .Where(x => x.ForMonth >= earliest && (x.Stage == ReminderStage.Reminder || x.Stage == ReminderStage.FollowUp))
                .ToList();

            int attempted = 0;
            foreach (var item in items)
            {
                Retainer r = item.Retainer;
                if (r.Status != RetainerStatus.Active) continue;
                if (LapseService.StageOf(item.DaysOverdue, policy) != "Reminder") continue;

                var mine = logs.Where(x => x.RetainerId == r.RetainerId && x.ForMonth == item.ForMonth).ToList();
                ReminderStage? next = null;

                if (!mine.Any(x => x.Stage == ReminderStage.Reminder))
                {
                    next = ReminderStage.Reminder;
                }
                else if (!mine.Any(x => x.Stage == ReminderStage.FollowUp))
                {
                    var first = mine.Where(x => x.Stage == ReminderStage.Reminder && x.IsSent).OrderBy(x => x.SentAt).FirstOrDefault();
                    if (first != null && first.SentAt <= DateTime.UtcNow.AddDays(-FollowUpAfterDays))
                        next = ReminderStage.FollowUp;
                }

                if (next == null) continue;
                await SendAsync(r, item.ForMonth, next.Value, null, agencyName);
                attempted++;
            }
            return attempted;
        }
    }
}