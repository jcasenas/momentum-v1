using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.domain.entities;
using MomentumCRM.Helpers;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    // Change an agency's name and country. The code stays the same: it is the username prefix and the database key.
    public class AgencyEditDialog : FormDialog
    {
        private readonly AgencyClient _client;
        private readonly Company _existing;

        private readonly TextBox txtName = new TextBox { MaxLength = 200, Width = 384 };
        private readonly ComboBox cboCountry = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 384 };

        public AgencyEditDialog(AgencyClient client, Company existing) : base("Edit agency")
        {
            _client = client;
            _existing = existing;

            AddField("Agency name", txtName);
            AddField("Country", cboCountry);
            AddNote("Mobile numbers already saved keep their format. New ones follow the country you select.");

            txtName.Text = existing.CompanyName;
            cboCountry.Items.AddRange(PhoneFormats.All);
            cboCountry.SelectedItem = PhoneFormats.For(existing.Country);
        }

        protected override Task LoadAsync()
        {
            return Task.FromResult(0);
        }

        protected override async Task<string> SaveAsync()
        {
            var country = cboCountry.SelectedItem as PhoneFormat;
            var x = new Company
            {
                CompanyId = _existing.CompanyId,
                CompanyName = txtName.Text.Trim(),
                Country = country != null ? country.Code : ""
            };
            var result = await _client.UpdateAsync(x);
            return result.Success ? null : result.Error;
        }
    }
}