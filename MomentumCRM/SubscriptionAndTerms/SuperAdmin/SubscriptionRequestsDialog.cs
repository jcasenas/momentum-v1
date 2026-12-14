using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.Helpers;
using MomentumCRM.Services;

namespace MomentumCRM.Forms
{
    // Super Admin: the plan change and cancellation requests from the agencies.
    public partial class SubscriptionRequestsDialog : Form
    {
        private readonly SubscriptionRequestClient _client;
        private List<SubscriptionRequest> _all = new List<SubscriptionRequest>();
        private List<SubscriptionRequest> _shown = new List<SubscriptionRequest>();

        public SubscriptionRequestsDialog(SubscriptionRequestClient client)
        {
            InitializeComponent();
            _client = client;

            lblTitle.ForeColor = Theme.InkBlue;

            chkPending.CheckedChanged += (s, e) => ApplyFilter();
            grid.SelectionChanged += (s, e) => UpdateButtons();
            btnApprove.Click += async (s, e) => await DecideAsync(true);
            btnDecline.Click += async (s, e) => await DecideAsync(false);
            btnClose.Click += (s, e) => Close();

            Shown += async (s, e) => await LoadAsync();
        }

        private async Task LoadAsync()
        {
            var result = await _client.ListAsync(false);
            if (IsDisposed) return;

            if (!result.Success) MessageBox.Show(this, result.Error, "Subscription requests");
            _all = result.Data ?? new List<SubscriptionRequest>();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            _shown = _all.Where(r => !chkPending.Checked || r.Status == SubscriptionRequestStatus.Pending).ToList();

            grid.Rows.Clear();
            foreach (SubscriptionRequest r in _shown)
            {
                grid.Rows.Add(r.AgencyName, r.Type.ToString(), PlanText(r), r.Reason ?? "-",
                              DateTime.SpecifyKind(r.RequestedAt, DateTimeKind.Utc).ToLocalTime().ToString("MMM d, yyyy"), StatusText(r));
            }
            grid.ClearSelection();
            UpdateButtons();
        }

        private static string PlanText(SubscriptionRequest r)
        {
            if (r.Type == SubscriptionRequestType.Cancellation)
                return r.CurrentPlanName + (r.PeriodEnd.HasValue ? ", ends " + r.PeriodEnd.Value.ToString("MMM d, yyyy") : "");
            return r.CurrentPlanName + " to " + r.RequestedPlanName;
        }

        private static string StatusText(SubscriptionRequest r)
        {
            string end = r.PeriodEnd.HasValue ? r.PeriodEnd.Value.ToString("MMM d, yyyy") : "period end";
            if (r.Status == SubscriptionRequestStatus.Approved)
                return r.AppliedAt.HasValue ? "Approved" : "Approved, starts " + end;
            if (r.Status == SubscriptionRequestStatus.Pending) return "Pending";
            return r.Status + (string.IsNullOrEmpty(r.DecisionNote) ? "" : ": " + r.DecisionNote);
        }

        private SubscriptionRequest Selected()
        {
            if (grid.SelectedRows.Count == 0) return null;
            int index = grid.SelectedRows[0].Index;
            return index >= 0 && index < _shown.Count ? _shown[index] : null;
        }

        private void UpdateButtons()
        {
            SubscriptionRequest r = Selected();
            bool pending = r != null && r.Status == SubscriptionRequestStatus.Pending;
            btnApprove.Enabled = pending;
            btnDecline.Enabled = pending;

            int waiting = _all.Count(x => x.Status == SubscriptionRequestStatus.Pending);
            lblHint.Text = r == null
                ? waiting + (waiting == 1 ? " request is waiting." : " requests are waiting.")
                : r.Type == SubscriptionRequestType.Cancellation
                    ? "A cancelled agency keeps access until its period ends. Don't renew it after that."
                    : "An upgrade starts when approved. A downgrade starts when you renew the subscription.";
        }

        private async Task DecideAsync(bool approve)
        {
            SubscriptionRequest r = Selected();
            if (r == null || r.Status != SubscriptionRequestStatus.Pending) return;

            using (var dialog = new DecisionDialog(_client, r, approve))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
            }
            await LoadAsync();
        }
    }
}