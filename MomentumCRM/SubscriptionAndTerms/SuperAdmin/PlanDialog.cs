using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.domain.entities;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    public class PlanDialog : FormDialog
    {
        private readonly PlatformClient _client;
        private readonly SubscriptionPlan _existing;

        private readonly TextBox txtName = new TextBox { MaxLength = 50, Width = 384 };
        private readonly NumericUpDown numFee = new NumericUpDown { DecimalPlaces = 2, Minimum = 0, Maximum = 99999999, Increment = 500, ThousandsSeparator = true, Width = 160 };
        private readonly NumericUpDown numUsers = new NumericUpDown { Minimum = 1, Maximum = 10000, Value = 10, Width = 120 };
        private readonly NumericUpDown numBranches = new NumericUpDown { Minimum = 0, Maximum = 1000, Value = 0, Width = 120 };
        private readonly CheckBox chkBi = new CheckBox { Text = "Dashboard and Reports", Checked = true, AutoSize = true };
        private readonly CheckBox chkBranching = new CheckBox { Text = "Agency can have branches", AutoSize = true };
        private readonly CheckBox chkActive = new CheckBox { Text = "Active (can be given to agencies)", Checked = true, AutoSize = true };

        public PlanDialog(PlatformClient client, SubscriptionPlan existing) : base(existing == null ? "Add plan" : "Edit plan")
        {
            _client = client;
            _existing = existing;

            AddField("Plan name", txtName);
            AddField("Monthly fee (PHP)", numFee);
            AddField("Maximum active users", numUsers);
            AddField("Business Intelligence", chkBi);
            AddField("Branching", chkBranching);
            AddField("Maximum branches", numBranches);
            AddField("Status", chkActive);

            numBranches.Enabled = false;
            chkBranching.CheckedChanged += (s, e) =>
            {
                numBranches.Enabled = chkBranching.Checked;
                if (chkBranching.Checked && numBranches.Value == 0) numBranches.Value = 5;
                if (!chkBranching.Checked) numBranches.Value = 0;
            };

            if (existing != null)
            {
                txtName.Text = existing.Name;
                numFee.Value = existing.MonthlyFee;
                numUsers.Value = existing.MaxUsers;
                numBranches.Value = existing.MaxBranches;
                chkBranching.Checked = existing.MaxBranches > 0;
                chkBi.Checked = existing.HasBusinessIntelligence;
                chkActive.Checked = existing.IsActive;
            }
        }

        protected override async Task<string> SaveAsync()
        {
            var x = new SubscriptionPlan
            {
                SubscriptionPlanId = _existing != null ? _existing.SubscriptionPlanId : 0,
                Name = txtName.Text.Trim(),
                MonthlyFee = numFee.Value,
                MaxUsers = (int)numUsers.Value,
                MaxBranches = chkBranching.Checked ? (int)numBranches.Value : 0,
                HasBusinessIntelligence = chkBi.Checked,
                IsActive = chkActive.Checked
            };

            if (_existing == null)
            {
                var added = await _client.AddPlanAsync(x);
                return added.Success ? null : added.Error;
            }

            var updated = await _client.UpdatePlanAsync(x);
            return updated.Success ? null : updated.Error;
        }
    }
}