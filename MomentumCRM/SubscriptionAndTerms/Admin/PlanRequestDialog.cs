using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.domain.entities;
using MomentumCRM.Helpers;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    // The agency Admin compares the plans and asks for an upgrade or a downgrade.
    public class PlanRequestDialog : FormDialog
    {
        private class Choice
        {
            public SubscriptionPlan Plan;
            public bool IsCurrent;
            public override string ToString() { return Plan.Name + (IsCurrent ? " (your plan)" : ""); }
        }

        private readonly SubscriptionRequestClient _client;
        private readonly CompanySubscription _current;
        private readonly bool _blocked;

        private readonly ComboBox cboPlan = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 384 };
        private readonly Label lblDetails = new Label { AutoSize = false, Width = 384, Height = 132 };
        private readonly TextBox txtReason = new TextBox { Multiline = true, Width = 384, Height = 70, MaxLength = 500 };

        public PlanRequestDialog(SubscriptionRequestClient client, CompanySubscription current, bool blocked) : base("Plans and upgrades")
        {
            _client = client;
            _current = current;
            _blocked = blocked;

            lblDetails.Font = F.R(9.5f);
            lblDetails.ForeColor = Theme.InkBlue;

            AddNote(current == null
                ? "Your agency has no active plan."
                : "You are on " + current.PlanName + " until " + current.EndDate.ToString("MMM d, yyyy") + ". Pick a plan to see what it includes.");
            AddField("Plan", cboPlan);
            AddField("What it includes", lblDetails);
            AddField("Reason (optional)", txtReason);
            AddNote(blocked
                ? "You already have a request waiting. Withdraw it to send another."
                : "An upgrade starts as soon as it is approved. A downgrade starts when your subscription renews, and only if your users and branches fit the smaller plan.");

            SaveText = "Send request";
            cboPlan.SelectedIndexChanged += (s, e) => ShowDetails();
        }

        protected override async Task LoadAsync()
        {
            var plans = await _client.PlansAsync();
            if (!plans.Success) ShowError(plans.Error);

            List<SubscriptionPlan> list = plans.Data ?? new List<SubscriptionPlan>();
            foreach (SubscriptionPlan p in list)
                cboPlan.Items.Add(new Choice { Plan = p, IsCurrent = _current != null && p.SubscriptionPlanId == _current.SubscriptionPlanId });

            Choice mine = cboPlan.Items.Cast<Choice>().FirstOrDefault(c => c.IsCurrent);
            if (mine != null) cboPlan.SelectedItem = mine;
            else if (cboPlan.Items.Count > 0) cboPlan.SelectedIndex = 0;
        }

        private void ShowDetails()
        {
            var choice = cboPlan.SelectedItem as Choice;
            if (choice == null) { lblDetails.Text = ""; return; }

            SubscriptionPlan p = choice.Plan;
            string kind = "";
            if (choice.IsCurrent) kind = "This is your current plan.";
            else if (_current != null) kind = p.MonthlyFee >= _current.MonthlyFee ? "This would be an upgrade." : "This would be a downgrade.";

            lblDetails.Text = Painter.Money(p.MonthlyFee) + " a month\n"
                + "Up to " + p.MaxUsers + " active users\n"
                + (p.MaxBranches == 0 ? "No branches" : "Up to " + p.MaxBranches + (p.MaxBranches == 1 ? " branch" : " branches")) + "\n"
                + (p.HasBusinessIntelligence
                    ? "Business Intelligence: Dashboard charts, Reports and Open Retention"
                    : "No Business Intelligence: the Dashboard has numbers and lists only") + "\n\n"
                + kind;
        }

        protected override async Task<string> SaveAsync()
        {
            if (_blocked) return "You already have a request waiting. Withdraw it to send another.";

            var choice = cboPlan.SelectedItem as Choice;
            if (choice == null || choice.IsCurrent) return "Select a plan other than your current one.";

            var result = await _client.RequestChangeAsync(choice.Plan.SubscriptionPlanId, txtReason.Text.Trim());
            return result.Success ? null : result.Error;
        }
    }
}