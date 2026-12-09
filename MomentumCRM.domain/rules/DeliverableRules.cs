using System;
using System.Collections.Generic;
using System.Linq;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.rules
{
    // Validation for deliverables and the steps staff take. The API runs it before saving.
    public static class DeliverableRules
    {
        public static List<string> ValidateAssignment(DeliverableDto x, bool creating)
        {
            var errors = new List<string>();

            if (creating && x.ContentRequestId <= 0) errors.Add("Select an approved request.");

            var platforms = (x.Platforms ?? new List<DeliverablePlatformDto>()).Select(p => p.Platform).ToList();
            if (platforms.Count == 0) errors.Add("Select at least one platform.");
            else if (platforms.Any(p => !Enum.IsDefined(typeof(Platform), p))) errors.Add("Select a valid platform.");
            else if (platforms.Distinct().Count() != platforms.Count) errors.Add("Each platform can only be picked once.");

            if (x.Title != null && x.Title.Trim().Length > 150) errors.Add("The title must be 150 characters or less.");
            if (x.VideographerId <= 0) errors.Add("Select a videographer.");
            if (x.EditorId <= 0) errors.Add("Select an editor.");
            if (x.SocialMediaManagerId <= 0) errors.Add("Select a social media manager.");

            return errors;
        }

        public static List<string> ValidateAction(DeliverableActionRequest r, DateTime today)
        {
            var errors = new List<string>();

            if (!Enum.IsDefined(typeof(DeliverableAction), r.Action))
            {
                errors.Add("Unknown action.");
                return errors;
            }

            switch (r.Action)
            {
                case DeliverableAction.SubmitFootage:
                case DeliverableAction.SubmitEdit:
                    if (!IsWebLink(r.Link)) errors.Add("Enter a link that starts with http:// or https://.");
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
                        else if (p.Caption.Trim().Length > 1000) errors.Add("The caption for " + name + " must be 1000 characters or less.");
                        if (p.PostAt == null) errors.Add("Choose when " + name + " will be posted.");
                        else if (p.PostAt.Value.Date < today.Date) errors.Add("The posting date for " + name + " can't be in the past.");
                    }
                    break;

                case DeliverableAction.RejectVideo:
                case DeliverableAction.RejectCaption:
                    if (string.IsNullOrWhiteSpace(r.Note)) errors.Add("Say what needs to change.");
                    else if (r.Note.Trim().Length > 500) errors.Add("The note must be 500 characters or less.");
                    break;
            }

            return errors;
        }

        private static bool IsWebLink(string? link)
        {
            if (string.IsNullOrWhiteSpace(link) || link.Trim().Length > 500) return false;
            return Uri.TryCreate(link.Trim(), UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }
    }
}