using System;
using System.Collections.Generic;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.rules
{
    // Validation for Inquiries, Complaints and Feedback. The API runs it before saving.
    public static class InteractionRules
    {
        // Returns the problems found. An empty list means the record is valid.
        public static List<string> Validate(InteractionKind kind, CustomerInteraction x)
        {
            var errors = new List<string>();

            if (x.CustomerId <= 0)
                errors.Add("Select a customer.");

            if (string.IsNullOrWhiteSpace(x.Subject))
                errors.Add("Subject is required.");
            else if (x.Subject.Length > 150)
                errors.Add("Subject must be 150 characters or less.");

            if (x.Details != null && x.Details.Length > 1000)
                errors.Add("Details must be 1000 characters or less.");

            // Only Feedback is rated. A complaint is already negative, so it has no rating.
            if (kind == InteractionKind.Feedback)
            {
                if (x.Rating == null || x.Rating < 1 || x.Rating > 5)
                    errors.Add("Rating must be from 1 to 5.");
            }
            else if (x.Rating != null)
            {
                errors.Add(kind == InteractionKind.Inquiry ? "An inquiry has no rating." : "A complaint has no rating.");
            }

            if (!Enum.IsDefined(typeof(InteractionStatus), x.Status))
                errors.Add("Select a valid status.");

            if (x.Status == InteractionStatus.Resolved && string.IsNullOrWhiteSpace(x.ResolutionNote))
                errors.Add("Add a resolution note before marking it Resolved.");

            if (x.ResolutionNote != null && x.ResolutionNote.Length > 500)
                errors.Add("Resolution note must be 500 characters or less.");

            return errors;
        }
    }
}