using System.Threading.Tasks;
using MomentumCRM.domain.entities;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    public partial class PasswordDialog : FormDialog
    {
        private readonly UserClient _client;
        private readonly Employee _user;

        // Notice: No control declarations here! They are in PasswordDialog.Designer.cs

        public PasswordDialog() : this(null, null) { } // Designer-only

        public PasswordDialog(UserClient client, Employee user) : base("Reset password")
        {
            InitializeComponent();
            _client = client;
            _user = user;

            AddNote("New password for " + user.FullName + " (" + user.Username + ").");
        }

        protected override async Task<string> SaveAsync()
        {
            if (txtPassword.Text != txtConfirm.Text)
                return "The passwords don't match.";

            var result = await _client.SetPasswordAsync(_user.EmployeeId, txtPassword.Text);
            return result.Success ? null : result.Error;
        }
    }
}