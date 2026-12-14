using System;
using System.Collections.Generic;
using System.Linq;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.rules
{
    // Validation for deliverables and the steps staff take. The API runs it before saving.
    public static class DeliverableRules
    {
        public static List<string> ValidateAssignment(Deliverable x, bool creating)
        {
            var errors = new List<string>();

            if (creating && x.ContentRequestId <= 0) errors.Add("Select an approved request.");

            var platforms = (x.Platforms ?? new List<DeliverablePlatform>()).Select(p => p.Platform).ToList();
            if (platforms.Count == 0) errors.Add("Select at least one platform.");
            else if (platforms.Any(p => !Enum.IsDefined(typeof(Platform), p))) errors.Add("Select a valid platform.");
            else if (platforms.Distinct().Count() != platforms.Count) errors.Add("Each platform can only be picked once.");

            if (x.Title != null && x.Title.Trim().Length > 150) errors.Add("The title must be 150 characters or less.");
            if (x.VideographerId <= 0) errors.Add("Select a videographer.");
            if (x.EditorId <= 0) errors.Add("Select an editor.");
            if (x.SocialMediaManagerId <= 0) errors.Add("Select a social media manager.");

            return errors;
        }

        // The step comes from the URL. The details come in a Deliverable:
        // SubmitFootage uses RawFootageLink, SubmitEdit uses EditedVideoLink, SubmitCaption uses Platforms (caption and PostAt), and a rejection uses ReviewNote.
        public static List<string> ValidateAction(DeliverableAction step, Deliverable r, DateTime today)
        {
            var errors = new List<string>();

            if (!Enum.IsDefined(typeof(DeliverableAction), step))
            {
                errors.Add("Unknown action.");
                return errors;
            }

            switch (step)
            {
                case DeliverableAction.SubmitFootage:
                    if (!IsWebLink(r.RawFootageLink)) errors.Add("Enter a link that starts with http:// or https://.");
                    break;

                case DeliverableAction.SubmitEdit:
                    if (!IsWebLink(r.EditedVideoLink)) errors.Add("Enter a link that starts with http:// or https://.");
                    break;

                case DeliverableAction.SubmitCaption:
                    if (r.Platforms == null || r.Platforms.Count == 0)
                    {
                        errors.Add("Write the caption.");
                        break;
                    }
                    foreach (var p in r.Platforms)
                    {
                        string name = p.Platform.ToString();
                        if (string.IsNullOrWhiteSpace(p.Caption)) errors.Add("Write the caption for " + name + ".");
                        else if (p.Caption!.Trim().Length > 1000) errors.Add("The caption for " + name + " must be 1000 characters or less.");
                        if (p.PostAt == null) errors.Add("Choose when " + name + " will be posted.");
                        else if (p.PostAt.Value.Date < today.Date) errors.Add("The posting date for " + name + " can't be in the past.");
                    }
                    break;

                case DeliverableAction.RejectVideo:
                case DeliverableAction.RejectCaption:
                    if (string.IsNullOrWhiteSpace(r.ReviewNote)) errors.Add("Say what needs to change.");
                    else if (r.ReviewNote!.Trim().Length > 500) errors.Add("The note must be 500 characters or less.");
                    break;
            }

            return errors;
        }

        private static bool IsWebLink(string? link)
        {
            if (string.IsNullOrWhiteSpace(link) || link!.Trim().Length > 500) return false;
            return Uri.TryCreate(link.Trim(), UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }
    }
}