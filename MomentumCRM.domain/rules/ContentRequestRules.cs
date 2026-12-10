using System;
using System.Collections.Generic;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.rules
{
    // Validation for content requests. The API runs it before saving.
    public static class ContentRequestRules
    {
        public static List<string> Validate(ContentRequest x, DateTime today)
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

        // The Admin's answer: status is Approved or Rejected, with a note (required when rejecting)
        public static List<string> ValidateReview(ContentRequestStatus status, string? note)
        {
            var errors = new List<string>();

            if (status != ContentRequestStatus.Approved && status != ContentRequestStatus.Rejected)
                errors.Add("Choose approve or reject.");
            else if (status == ContentRequestStatus.Rejected && string.IsNullOrWhiteSpace(note))
                errors.Add("Give a reason when rejecting a request.");

            if (note != null && note.Length > 500)
                errors.Add("The note must be 500 characters or less.");

            return errors;
        }
    }
}