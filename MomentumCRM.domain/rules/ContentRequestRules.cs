using System;
using System.Collections.Generic;
using MomentumCRM.domain.dtos;

namespace MomentumCRM.domain.rules
{
    // Validation for content requests. The API runs it before saving.
    public static class ContentRequestRules
    {
        public static List<string> Validate(ContentRequestDto x, DateTime today)
        {
            var errors = new List<string>();

            if (x.CustomerId <= 0)
                errors.Add("Select a customer.");

            if (string.IsNullOrWhiteSpace(x.Brief))
                errors.Add("Write the brief.");
            else if (x.Brief.Trim().Length > 1000)
                errors.Add("The brief must be 1000 characters or less.");

            if (x.DueDate != null && x.DueDate.Value.Date < today.Date)
                errors.Add("The due date can't be in the past.");

            return errors;
        }

        public static List<string> ValidateReview(ReviewRequest x)
        {
            var errors = new List<string>();

            if (!x.Approve && string.IsNullOrWhiteSpace(x.Note))
                errors.Add("Give a reason when rejecting a request.");

            if (x.Note != null && x.Note.Length > 500)
                errors.Add("The note must be 500 characters or less.");

            return errors;
        }
    }
}