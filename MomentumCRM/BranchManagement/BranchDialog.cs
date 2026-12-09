using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    public class BranchDialog : FormDialog
    {
        private readonly BranchClient _client;
        private readonly BranchDto _existing;

        private readonly TextBox txtName = new TextBox { MaxLength = 100, Width = 384 };
        private readonly TextBox txtLocation = new TextBox { MaxLength = 200, Width = 384 };
        private readonly CheckBox chkActive = new CheckBox { Text = "Active", Checked = true, AutoSize = true };

        public BranchDialog(BranchClient client, BranchDto existing) : base(existing == null ? "Add branch" : "Edit branch")
        {
            _client = client;
            _existing = existing;

            AddField("Branch name", txtName);
            AddField("Location (optional)", txtLocation);
            AddField("Status", chkActive);

            if (existing != null)
            {
                txtName.Text = existing.Name;
                txtLocation.Text = existing.Location ?? "";
                chkActive.Checked = existing.IsActive;
            }
        }

        protected override async Task<string> SaveAsync()
        {
            var x = new BranchDto
            {
                Id = _existing != null ? _existing.Id : 0,
                Name = txtName.Text.Trim(),
                Location = string.IsNullOrWhiteSpace(txtLocation.Text) ? null : txtLocation.Text.Trim(),
                IsActive = chkActive.Checked
            };

            if (_existing == null)
            {
                var added = await _client.AddAsync(x);
                return added.Success ? null : added.Error;
            }

            var updated = await _client.UpdateAsync(x);
            return updated.Success ? null : updated.Error;
        }
    }
}