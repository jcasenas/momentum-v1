using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.Helpers;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    public partial class UserDialog : FormDialog
    {
        private static readonly string[] Roles = { "Admin", "Manager", "Staff" };
        private static readonly string[] StaffTypes = { "Videographer", "Editor", "Social Media Manager" };

        private readonly UserClient _client;
        private readonly Employee _existing;

        public UserDialog() : this(null, null) { } // Designer-only

        public UserDialog(UserClient client, Employee existing)
            : base(existing == null ? "Add user" : "Edit user")
        {
            InitializeComponent();
            _client = client;
            _existing = existing;

            // Username prefix follows the agency you're logged into (a., b. or c.)
            string code = App.Session.CompanyCode;
            if (!string.IsNullOrWhiteSpace(code))
                lblPrefix.Text = code.Trim().ToLowerInvariant() + ".";

            // Mobile number: the agency's country code stays in front, digits only, grouped as you type
            PhoneInput.Attach(txtMobile, App.Session.CountryCode);

            // Block digits in the full name (typed or pasted)
            txtFullName.KeyPress += (s, e) => { if (char.IsDigit(e.KeyChar)) e.Handled = true; };
            txtFullName.TextChanged += (s, e) =>
            {
                if (txtFullName.Text.Any(char.IsDigit))
                {
                    int pos = txtFullName.SelectionStart;
                    string clean = new string(txtFullName.Text.Where(c => !char.IsDigit(c)).ToArray());
                    txtFullName.Text = clean;
                    txtFullName.SelectionStart = Math.Min(pos, clean.Length);
                }
            };

            cboRole.Items.AddRange(Roles);
            cboStaffType.Items.AddRange(StaffTypes);
            cboRole.SelectedItem = "Staff";
            cboStaffType.SelectedIndex = 0;
            cboRole.SelectedIndexChanged += (s, e) => cboStaffType.Enabled = (cboRole.SelectedItem as string) == "Staff";

            if (existing != null)
            {
                txtFullName.Text = existing.FullName;
                txtEmail.Text = existing.Email ?? "";
                PhoneInput.Show(txtMobile, existing.MobileNumber, App.Session.CountryCode);
                txtUsername.Text = existing.Username;
                txtUsername.Enabled = false;
                cboRole.SelectedItem = existing.Role.ToString();
                if (existing.StaffType.HasValue)
                    cboStaffType.SelectedItem = TextUtil.Humanize(existing.StaffType.Value.ToString());
                chkActive.Checked = existing.IsActive;
            }
            cboStaffType.Enabled = (cboRole.SelectedItem as string) == "Staff";
        }

        protected override async Task LoadAsync()
        {
            if (!App.Session.BranchingEnabled) return;

            var branches = await new BranchClient(App.Api).ListAsync();
            if (!branches.Success) ShowError(branches.Error);

            var list = new List<Branch> { new Branch { BranchId = 0, Name = "(no branch)" } };
            list.AddRange(branches.Data ?? new List<Branch>());
            cboBranch.DataSource = list;

            if (_existing != null && _existing.BranchId.HasValue)
                cboBranch.SelectedValue = _existing.BranchId.Value;
        }

        protected override async Task<string> SaveAsync()
        {
            if (_existing == null && txtPassword.Text != txtConfirm.Text)
                return "The passwords don't match.";

            string email = txtEmail.Text.Trim();
            if (email.Length > 0 && !ContactRules.IsValidEmail(email))
                return "Enter a valid email address.";

            string mobile, mobileError;
            if (!PhoneInput.Read(txtMobile, App.Session.CountryCode, false, out mobile, out mobileError))
                return mobileError;

            string role = cboRole.SelectedItem as string;
            int branchId = cboBranch.SelectedValue is int ? (int)cboBranch.SelectedValue : 0;

            var x = new Employee
            {
                EmployeeId = _existing != null ? _existing.EmployeeId : 0,
                Username = txtUsername.Text.Trim(),
                Password = _existing == null ? txtPassword.Text : null,
                FullName = txtFullName.Text.Trim(),
                Email = email.Length == 0 ? null : email,
                MobileNumber = mobile,
                Role = (Role)Enum.Parse(typeof(Role), role ?? "Staff"),
                StaffType = role == "Staff" ? (StaffType?)(StaffType)Enum.Parse(typeof(StaffType), TextUtil.Dehumanize(cboStaffType.SelectedItem as string)) : null,
                BranchId = branchId == 0 ? (int?)null : branchId,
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