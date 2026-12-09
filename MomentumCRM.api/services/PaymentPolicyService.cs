using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.services
{
    // Reads and saves the agency's payment policy (the days for each step of the lapse policy)
    public class PaymentPolicyService
    {
        private readonly TenantCrmDbContext _ctx;

        public PaymentPolicyService(TenantCrmDbContext ctx)
        {
            _ctx = ctx;
        }

        public PaymentPolicyDto Get()
        {
            var p = new LapseService(_ctx).GetPolicy();
            return new PaymentPolicyDto { ReminderAfterDays = p.ReminderAfterDays, PauseAfterDays = p.PauseAfterDays, TerminateAfterDays = p.TerminateAfterDays };
        }

        public void Save(PaymentPolicyDto dto, List<string> errors)
        {
            errors.AddRange(PaymentPolicyRules.Validate(dto));
            if (errors.Count > 0) return;

            // A tenant has one row. It is created the first time the Admin saves.
            var row = _ctx.PaymentPolicies.OrderByDescending(p => p.UpdatedAt).FirstOrDefault();
            if (row == null)
            {
                row = new PaymentPolicy();
                _ctx.PaymentPolicies.Add(row);
            }

            row.ReminderAfterDays = dto.ReminderAfterDays;
            row.PauseAfterDays = dto.PauseAfterDays;
            row.TerminateAfterDays = dto.TerminateAfterDays;
            row.UpdatedAt = DateTime.UtcNow;
            row.IsSynced = false;
            _ctx.SaveChanges();
        }
    }
}
