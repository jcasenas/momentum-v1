using System;
using System.Collections.Generic;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.rules
{
    // Validation for tiers, retainers and contracts. The API runs it before saving.
    public static class AgreementRules
    {
        public static List<string> ValidateTier(TierDto x)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(x.Name))
                errors.Add("Tier name is required.");
            else if (x.Name.Trim().Length > 50)
                errors.Add("Tier name must be 50 characters or less.");

            if (x.MonthlyFee <= 0 || x.MonthlyFee > 99999999.99m)
                errors.Add("Monthly fee must be more than 0.");

            if (x.VideosPerMonth < 1 || x.VideosPerMonth > 100)
                errors.Add("Videos per month must be from 1 to 100.");

            return errors;
        }

        public static List<string> ValidatePromotion(PromotionDto x)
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

        public static List<string> ValidateRetainer(RetainerDto x)
        {
            var errors = new List<string>();

            if (x.CustomerId <= 0) errors.Add("Select a customer.");
            if (x.RetainerTierId <= 0) errors.Add("Select a tier.");
            if (x.StartDate.Year < 2000) errors.Add("Enter a start date.");

            if (x.EndDate != null && x.EndDate.Value.Date <= x.StartDate.Date)
                errors.Add("The end date must be after the start date.");

            if (!Enum.IsDefined(typeof(RetainerStatus), x.Status))
                errors.Add("Select a status.");

            return errors;
        }

        public static List<string> ValidateContract(ContractDto x)
        {
            var errors = new List<string>();

            if (x.CustomerId <= 0) errors.Add("Select a customer.");
            if (x.SignedDate.Year < 2000) errors.Add("Enter the signed date.");
            if (x.ExpiryDate.Date <= x.SignedDate.Date) errors.Add("The expiry date must be after the signed date.");

            if (!Enum.IsDefined(typeof(ContractStatus), x.Status))
                errors.Add("Select a status.");

            return errors;
        }
    }
}