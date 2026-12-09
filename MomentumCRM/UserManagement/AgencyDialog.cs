using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.Helpers;
using MomentumCRM.Models;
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
            AddField("Database connection string", txtConnection);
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
            cboPlan.Items.AddRange((plans.Data ?? new List<PlanDto>()).ToArray());
            if (cboPlan.Items.Count > 0) cboPlan.SelectedIndex = 0;
        }

        protected override async Task<string> SaveAsync()
        {
            if (txtPassword.Text != txtConfirm.Text) return "The passwords don't match.";

            var plan = cboPlan.SelectedItem as PlanDto;
            var country = cboCountry.SelectedItem as PhoneFormat;
            var result = await _client.CreateAsync(txtCode.Text.Trim(), txtName.Text.Trim(), country != null ? country.Code : "", txtConnection.Text.Trim(),
                txtServer.Text.Trim(), txtDatabase.Text.Trim(), plan != null ? plan.Id : 0, txtAdminName.Text.Trim(), txtPassword.Text);
            return result.Success ? null : result.Error;
        }
    }
}