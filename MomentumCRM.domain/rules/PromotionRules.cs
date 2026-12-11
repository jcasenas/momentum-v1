using System.Collections.Generic;
using MomentumCRM.domain.entities;

namespace MomentumCRM.domain.rules
{
    // Validation for promotions. The API runs it before saving.
    public static class PromotionRules
    {
        public static List<string> Validate(Promotion x)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(x.Name))
                errors.Add("Promotion name is required.");
            else if (x.Name.Trim().Length > 100)
                errors.Add("Promotion name must be 100 characters or less.");

            if (x.PercentOff <= 0 || x.PercentOff > 100)
                errors.Add("Percent off must be more than 0 and at most 100.");

            if (x.StartDate.Year < 2000) errors.Add("Enter a start date.");
            if (x.EndDate.Date < x.StartDate.Date) errors.Add("The end date can't be before the start date.");

            return errors;
        }
    }
}