using System;
using System.Collections.Generic;
using MomentumCRM.domain.dtos;

namespace MomentumCRM.domain.rules
{
    // Validation for recording a payment. The API runs it before saving.
    public static class PaymentRules
    {
        public static List<string> Validate(PaymentDto x, DateTime today)
        {
            var errors = new List<string>();

            if (x.RetainerId <= 0)
                errors.Add("Select a retainer.");

            if (x.Amount <= 0 || x.Amount > 99999999.99m)
                errors.Add("Amount must be more than 0.");

            if (x.ForMonth.Year < 2000)
                errors.Add("Select the month this payment is for.");
            else if (new DateTime(x.ForMonth.Year, x.ForMonth.Month, 1) > new DateTime(today.Year, today.Month, 1))
                errors.Add("You can't record a payment for a future month.");

            if (x.PaidDate == null)
                errors.Add("Enter the date it was paid.");
            else if (x.PaidDate.Value.Date > today.Date)
                errors.Add("The paid date can't be in the future.");

            return errors;
        }
    }
}