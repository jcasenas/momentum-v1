using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    // Change your own password. The API checks the current one.
    public class ChangePasswordDialog : FormDialog
    {
        private readonly AccountClient _client;

        private readonly TextBox txtCurrent = new TextBox { MaxLength = 100, Width = 384, UseSystemPasswordChar = true };
        private readonly TextBox txtNew = new TextBox { MaxLength = 100, Width = 384, UseSystemPasswordChar = true };
        private readonly TextBox txtConfirm = new TextBox { MaxLength = 100, Width = 384, UseSystemPasswordChar = true };

        public ChangePasswordDialog(AccountClient client) : base("Change password")
        {
            _client = client;

            AddField("Current password", txtCurrent);
            AddField("New password (at least 6 characters)", txtNew);
            AddField("Confirm new password", txtConfirm);

            SaveText = "Change password";
        }

        protected override async Task<string> SaveAsync()
        {
            if (txtNew.Text != txtConfirm.Text) return "The new passwords don't match.";

            var result = await _client.ChangePasswordAsync(txtCurrent.Text, txtNew.Text);
            return result.Success ? null : result.Error;
        }
    }
}