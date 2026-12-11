using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.domain.entities;
using MomentumCRM.Helpers;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    // Create an agency: code and name, plan, how to reach its database, and the first Admin
    public class AgencyDialog : FormDialog
    {
        private readonly AgencyClient _client;

        private readonly TextBox txtCode = new TextBox { MaxLength = 20, Width = 160 };
        private readonly TextBox txtName = new TextBox { MaxLength = 200, Width = 384 };
        private readonly ComboBox cboCountry = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 384 };
        private readonly ComboBox cboPlan = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 384 };
        private readonly TextBox txtConnection = new TextBox { Width = 384, UseSystemPasswordChar = true };
        private readonly TextBox txtServer = new TextBox { MaxLength = 200, Width = 384 };
        private readonly TextBox txtDatabase = new TextBox { MaxLength = 200, Width = 384 };
        private readonly TextBox txtAdminName = new TextBox { MaxLength = 100, Width = 384 };
        private readonly TextBox txtPassword = new TextBox { MaxLength = 100, Width = 384, UseSystemPasswordChar = true };
        private readonly TextBox txtConfirm = new TextBox { MaxLength = 100, Width = 384, UseSystemPasswordChar = true };

        public AgencyDialog(AgencyClient client) : base("Add agency")
        {
            _client = client;

            AddField("Agency code", txtCode);
            AddField("Agency name", txtName);
            AddField("Country", cboCountry);
            AddField("Plan", cboPlan);
            AddField("Database connection string (paste it from MonsterASP)", txtConnection);
            AddNote("No connection string? Enter the server and database name instead. The API then needs a shared template in its settings.");
            AddField("Database server", txtServer);
            AddField("Database name", txtDatabase);
            AddField("First Admin's full name", txtAdminName);
            AddField("First Admin's password (at least 6 characters)", txtPassword);
            AddField("Confirm password", txtConfirm);
            cboCountry.Items.AddRange(PhoneFormats.All);
            cboCountry.SelectedItem = PhoneFormats.For(PhoneFormats.DefaultCode);

            AddNote("The first Admin logs in as the code in lowercase followed by .admin (for example d.admin). "
                  + "The connection string is saved encrypted.");
        }

        protected override async Task LoadAsync()
        {
            var plans = await _client.PlansAsync();
            if (!plans.Success) ShowError(plans.Error);
            cboPlan.Items.AddRange((plans.Data ?? new List<SubscriptionPlan>()).ToArray());
            if (cboPlan.Items.Count > 0) cboPlan.SelectedIndex = 0;
        }

        protected override async Task<string> SaveAsync()
        {
            if (txtPassword.Text != txtConfirm.Text) return "The passwords don't match.";

            var plan = cboPlan.SelectedItem as SubscriptionPlan;
            var country = cboCountry.SelectedItem as PhoneFormat;
            var x = new Company
            {
                CompanyCode = txtCode.Text.Trim(),
                CompanyName = txtName.Text.Trim(),
                Country = country != null ? country.Code : "",
                ConnectionString = txtConnection.Text.Trim(),
                ServerName = txtServer.Text.Trim(),
                DatabaseName = txtDatabase.Text.Trim(),
                PlanId = plan != null ? plan.SubscriptionPlanId : 0,
                AdminFullName = txtAdminName.Text.Trim(),
                AdminPassword = txtPassword.Text
            };
            var result = await _client.CreateAsync(x);
            return result.Success ? null : result.Error;
        }
    }
}