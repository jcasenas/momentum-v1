using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.domain.entities;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    // Move an agency to another plan. The API refuses it if the agency already uses more than the new plan allows.
    public class ChangePlanDialog : FormDialog
    {
        private readonly AgencyClient _agencies;
        private readonly PlatformClient _platform;
        private readonly CompanySubscription _subscription;

        private readonly ComboBox cboPlan = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 384 };

        public ChangePlanDialog(AgencyClient agencies, PlatformClient platform, CompanySubscription subscription) : base("Change plan")
        {
            _agencies = agencies;
            _platform = platform;
            _subscription = subscription;

            AddNote(subscription.AgencyName + " is on " + subscription.PlanName + " until " + subscription.EndDate.ToString("MMM d, yyyy") + ".");
            AddField("New plan", cboPlan);
            AddNote("The end date stays the same. Only active plans can be chosen.");

            SaveText = "Change plan";
        }

        protected override async Task LoadAsync()
        {
            var plans = await _agencies.PlansAsync();
            if (!plans.Success) ShowError(plans.Error);

            List<SubscriptionPlan> list = plans.Data ?? new List<SubscriptionPlan>();
            cboPlan.Items.AddRange(list.ToArray());
            cboPlan.SelectedItem = list.FirstOrDefault(p => p.SubscriptionPlanId == _subscription.SubscriptionPlanId);
        }

        protected override async Task<string> SaveAsync()
        {
            var plan = cboPlan.SelectedItem as SubscriptionPlan;
            if (plan == null) return "Select a plan.";

            var result = await _platform.ChangePlanAsync(_subscription.CompanySubscriptionId, plan.SubscriptionPlanId);
            return result.Success ? null : result.Error;
        }
    }
}