using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.Helpers;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MomentumCRM.Forms
{
    public partial class CustomerDialog : DialogBase
    {
        public static readonly string[] ContentTypes =
        {
            "Lifestyle", "Fashion", "Beauty", "Finance", "Food", "Travel",
            "Fitness", "Tech", "Gaming", "Entertainment", "Education", "Other"
        };

        public static readonly string[] Statuses = { "Prospect", "Active", "Paused", "Churned" };

        private readonly CustomerClient _client;
        private readonly Customer _existing;
        private List<Employee> _managers = new List<Employee>();
        private bool _loading;

        public CustomerDialog() : this(null, null) { } // Designer-only

        public CustomerDialog(CustomerClient client, Customer existing)
        {
            InitializeComponent();
            _client = client;
            _existing = existing;

            Text = existing == null ? "Add customer" : "Edit customer";
            lblTitle.Text = Text;

            cboContentType.Items.AddRange(ContentTypes);
            cboContentType.SelectedIndex = 0;
            cboStatus.Items.AddRange(Statuses);
            cboStatus.SelectedItem = "Prospect";
            cboBranch.SelectedIndexChanged += (s, e) => { if (!_loading) FillManagers(null); };
            cboStatus.SelectedIndexChanged += (s, e) => { if (!_loading) ApplyManagerState(); };

            // Only agencies with branching (Tenant C) pick a branch; the dialog is AutoSize, so it shrinks.
            // Block digits in the name (typed or pasted)
            txtName.KeyPress += (s, e) => { if (char.IsDigit(e.KeyChar)) e.Handled = true; };
            txtName.TextChanged += (s, e) =>
            {
                if (txtName.Text.Any(char.IsDigit))
                {
                    int pos = txtName.SelectionStart;
                    string clean = new string(txtName.Text.Where(c => !char.IsDigit(c)).ToArray());
                    txtName.Text = clean;
                    txtName.SelectionStart = Math.Min(pos, clean.Length);
                }
            };

            lblBranch.Visible = cboBranch.Visible = App.Session.BranchingEnabled;

            // Mobile number: the agency's country code stays in front, digits only, grouped as you type
            PhoneInput.Attach(txtMobile, App.Session.CountryCode);
            lblMobile.Text = "Mobile number (optional)";

            AcceptButton = btnSave;
            CancelButton = btnCancel;
            btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
            btnSave.Click += async (s, e) => await RunAsync(SaveAsync);
            Load += async (s, e) => await RunAsync(LoadAsync);
        }

        private async Task LoadAsync()
        {
            _loading = true;

            if (App.Session.BranchingEnabled)
            {
                var branches = await new BranchClient(App.Api).ListAsync();
                if (!IsAlive) return;
                if (!branches.Success) lblError.Text = branches.Error;
                cboBranch.Items.AddRange((branches.Data ?? new List<Branch>()).ToArray());
                cboBranch.Enabled = App.Session.Role == "Admin";
            }

            var managers = await _client.ManagersAsync();
            if (!IsAlive) return;
            if (!managers.Success) lblError.Text = managers.Error;
            _managers = managers.Data ?? new List<Employee>();

            if (_existing != null)
            {
                txtName.Text = _existing.Name;
                txtEmail.Text = _existing.Email ?? "";
                PhoneInput.Show(txtMobile, _existing.MobileNumber, App.Session.CountryCode);
                txtNotes.Text = _existing.InternalNotes ?? "";
                cboContentType.SelectedItem = _existing.ContentType.ToString();
                cboStatus.SelectedItem = _existing.Status.ToString();
            }

            if (cboBranch.Items.Count > 0)
            {
                int branchId = _existing != null && _existing.BranchId.HasValue ? _existing.BranchId.Value
                             : App.Session.BranchId.HasValue ? App.Session.BranchId.Value : 0;
                cboBranch.SelectedItem = cboBranch.Items.Cast<Branch>().FirstOrDefault(b => b.BranchId == branchId) ?? cboBranch.Items[0];
            }

            _loading = false;
            FillManagers(_existing != null ? _existing.ManagerId : null);
        }

        private void FillManagers(int? selectId)
        {
            var branch = cboBranch.SelectedItem as Branch;
            IEnumerable<Employee> list = _managers;
            if (App.Session.BranchingEnabled && branch != null)
                list = list.Where(m => m.BranchId == branch.BranchId);

            cboManager.Items.Clear();
            cboManager.Items.Add(new Employee { EmployeeId = 0, FullName = "(no manager yet)" });
            cboManager.Items.AddRange(list.ToArray());

            Employee pick = selectId.HasValue ? cboManager.Items.Cast<Employee>().FirstOrDefault(m => m.EmployeeId == selectId.Value) : null;
            cboManager.SelectedItem = pick ?? cboManager.Items[0];
            ApplyManagerState();
        }

        // Prospects have no manager yet: grey the dropdown out and reset it.
        private void ApplyManagerState()
        {
            bool prospect = (cboStatus.SelectedItem as string) == "Prospect";
            cboManager.Enabled = !prospect;
            if (prospect && cboManager.Items.Count > 0) cboManager.SelectedIndex = 0;
        }

        private async Task SaveAsync()
        {
            lblError.Text = "";

            var x = new Customer();
            if (_existing != null) x.CustomerId = _existing.CustomerId;
            x.Name = txtName.Text.Trim();
            if (x.Name.Length == 0)
            {
                lblError.Text = "Name is required.";
                txtName.Focus();
                return;
            }
            x.Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim();
            string mobile, mobileError;
            if (!PhoneInput.Read(txtMobile, App.Session.CountryCode, false, out mobile, out mobileError))
            {
                lblError.Text = mobileError;
                txtMobile.Focus();
                return;
            }
            x.MobileNumber = mobile;
            x.InternalNotes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim();
            x.ContentType = (ContentType)Enum.Parse(typeof(ContentType), (string)cboContentType.SelectedItem);
            x.Status = (CustomerStatus)Enum.Parse(typeof(CustomerStatus), (string)cboStatus.SelectedItem);
            var branch = cboBranch.SelectedItem as Branch;
            x.BranchId = branch != null ? branch.BranchId : (int?)null;
            var manager = cboManager.SelectedItem as Employee;
            x.ManagerId = manager != null && manager.EmployeeId != 0 ? manager.EmployeeId : (int?)null;

            btnSave.Enabled = false;
            bool ok;
            string error;
            if (_existing == null)
            {
                var result = await _client.AddAsync(x);
                ok = result.Success;
                error = result.Error;
            }
            else
            {
                var result = await _client.UpdateAsync(x);
                ok = result.Success;
                error = result.Error;
            }
            if (!IsAlive) return;
            btnSave.Enabled = true;

            if (!ok)
            {
                lblError.Text = error;
                return;
            }

            DialogResult = DialogResult.OK;
        }
    }
}