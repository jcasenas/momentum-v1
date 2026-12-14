using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    // Super Admin: approve or decline one request. A reason is needed to decline.
    public class DecisionDialog : FormDialog
    {
        private readonly SubscriptionRequestClient _client;
        private readonly SubscriptionRequest _request;
        private readonly bool _approve;
        private readonly TextBox txtNote = new TextBox { Multiline = true, Width = 384, Height = 80, MaxLength = 500 };

        public DecisionDialog(SubscriptionRequestClient client, SubscriptionRequest request, bool approve)
            : base(approve ? "Approve request" : "Decline request")
        {
            _client = client;
            _request = request;
            _approve = approve;

            AddNote(request.AgencyName + ": " + Summary(request));
            if (!string.IsNullOrEmpty(request.Reason)) AddNote("Their reason: " + request.Reason);
            if (approve) AddNote(Effect(request));

            AddField(approve ? "Note (optional)" : "Reason for declining", txtNote);
            SaveText = approve ? "Approve" : "Decline";
        }

        public static string Summary(SubscriptionRequest r)
        {
            if (r.Type == SubscriptionRequestType.Cancellation) return "asks to cancel the " + r.CurrentPlanName + " subscription.";
            return "asks for a " + r.Type.ToString().ToLower() + " from " + r.CurrentPlanName + " to " + r.RequestedPlanName + ".";
        }

        private static string Effect(SubscriptionRequest r)
        {
            string end = r.PeriodEnd.HasValue ? r.PeriodEnd.Value.ToString("MMM d, yyyy") : "the end of the period";
            if (r.Type == SubscriptionRequestType.Upgrade)
                return "If you approve, the agency moves to " + r.RequestedPlanName + " now. The end date stays " + end + ".";
            if (r.Type == SubscriptionRequestType.Downgrade)
                return "If you approve, the agency stays on " + r.CurrentPlanName + " until " + end + ". " + r.RequestedPlanName
                     + " starts when you renew it, if their users and branches fit.";
            return "If you approve, the agency keeps access until " + end + " and then can't log in. Don't renew it unless they change their mind.";
        }

        protected override Task LoadAsync()
        {
            return Task.CompletedTask;
        }

        protected override async Task<string> SaveAsync()
        {
            string note = txtNote.Text.Trim();
            if (!_approve && note.Length == 0) return "Write a short reason, so the agency knows why.";

            var result = _approve
                ? await _client.ApproveAsync(_request.SubscriptionRequestId, note)
                : await _client.DeclineAsync(_request.SubscriptionRequestId, note);
            return result.Success ? null : result.Error;
        }
    }
}