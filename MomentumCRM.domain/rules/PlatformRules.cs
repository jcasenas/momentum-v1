using System.Collections.Generic;
using MomentumCRM.domain.entities;

namespace MomentumCRM.domain.rules
{
    // Validation for the Super Admin's screens
    public static class PlatformRules
    {
        public static List<string> ValidatePlan(SubscriptionPlan x)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(x.Name))
                errors.Add("Plan name is required.");
            else if (x.Name.Trim().Length > 50)
                errors.Add("Plan name must be 50 characters or less.");

            if (x.MonthlyFee <= 0 || x.MonthlyFee > 99999999.99m)
                errors.Add("Monthly fee must be more than 0.");

            if (x.MaxUsers < 1 || x.MaxUsers > 10000)
                errors.Add("Max users must be from 1 to 10000.");

            if (x.MaxBranches < 0 || x.MaxBranches > 1000)
                errors.Add("Max branches must be from 0 to 1000 (0 means no branches).");

            return errors;
        }

        public static List<string> ValidateTerms(TermsVersion x)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(x.Title))
                errors.Add("Give the terms a title.");
            else if (x.Title.Trim().Length > 150)
                errors.Add("The title must be 150 characters or less.");

            if (string.IsNullOrWhiteSpace(x.Body) || x.Body.Trim().Length < 20)
                errors.Add("Write the terms (at least 20 characters).");

            return errors;
        }
    }
}