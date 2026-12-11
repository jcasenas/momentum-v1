using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.Forms;
using MomentumCRM.Helpers;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MomentumCRM.UserControls
{
    // The logged-in person's own page (Admin, Manager, Staff and Super Admin): who they are, their contact details,
    // their branch if the agency has branches, and the way to change their password.
    public partial class ProfileScreen : ScreenBase, IRefreshable
    {
        private ProfileClient _client;
        private Label[] _captions;
        private Label[] _values;
        private int _rowHeight;

        public ProfileScreen()
        {
            InitializeComponent();

            // Fonts and colors that come from the theme (the Designer only places things)
            lblName.Font = F.B(16f);
            lblRole.Font = F.R(10f);
            foreach (Label caption in new[] { lblCapFullName, lblCapRole, lblCapUsername, lblCapEmail, lblCapMobile, lblCapBranch, lblCapAgency }) { caption.Font = F.M(8.5f); caption.ForeColor = Theme.StormBlue; }
            foreach (Label value in new[] { lblValFullName, lblValRole, lblValUsername, lblValEmail, lblValMobile, lblValBranch, lblValAgency }) { value.Font = F.R(10.5f); value.ForeColor = Theme.InkBlue; }

            _captions = new[] { lblCapFullName, lblCapRole, lblCapUsername, lblCapEmail, lblCapMobile, lblCapBranch, lblCapAgency };
            _values = new[] { lblValFullName, lblValRole, lblValUsername, lblValEmail, lblValMobile, lblValBranch, lblValAgency };
            _rowHeight = (int)details.RowStyles[0].Height;   // as laid out in the Designer (scaled for this screen)

            // a thin line under each row
            details.CellPaint += (s, e) =>
            {
                using (var pen = new Pen(Theme.Frost))
                    e.Graphics.DrawLine(pen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
            };

            if (IsDesignTime) return;

            _client = new ProfileClient(App.Api);

            btnPassword.Click += (s, e) =>
            {
                using (var dialog = new ChangePasswordDialog(new AccountClient(App.Api)))
                {
                    if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                        MessageBox.Show(FindForm(), "Your password was changed.", "My Profile");
                }
            };

            Fill(FromSession());
            Load += async (s, e) => await RunAsync(LoadAsync, "My Profile");
        }

        public Task RefreshAsync()
        {
            return RunAsync(LoadAsync, "My Profile");
        }

        // What the session already knows, shown straight away while the rest loads
        private static Employee FromSession()
        {
            UserSession s = App.Session;
            return new Employee
            {
                FullName = s.FullName,
                Username = s.Username,
                Role = (Role)Enum.Parse(typeof(Role), s.Role),
                StaffType = string.IsNullOrEmpty(s.StaffType) ? (StaffType?)null : (StaffType)Enum.Parse(typeof(StaffType), s.StaffType),
                CompanyName = s.CompanyName
            };
        }

        private async Task LoadAsync()
        {
            // The Super Admin has no agency record, so there is nothing more to load
            if (App.Session.IsSuperAdmin) return;

            int id = BeginLoad();
            var result = await _client.GetAsync();
            if (!IsLatest(id)) return;

            if (!result.Success) { ShowError(result.Error, "My Profile"); return; }
            if (result.Data != null) Fill(result.Data);
        }

        private void Fill(Employee p)
        {
            UserSession session = App.Session;
            bool platform = session.IsSuperAdmin;

            string role = TextUtil.Humanize(p.Role.ToString());
            if (p.StaffType.HasValue) role += "  -  " + TextUtil.Humanize(p.StaffType.Value.ToString());

            avatar.PersonName = p.FullName;
            lblName.Text = p.FullName;
            lblRole.Text = role;

            string branch = !string.IsNullOrEmpty(p.BranchName) ? p.BranchName
                          : p.Role == Role.Admin ? "All branches" : "";

            Set(0, p.FullName, true);
            Set(1, role, true);
            Set(2, p.Username, true);
            Set(3, p.Email, !platform);
            Set(4, p.MobileNumber, !platform);
            Set(5, branch, !platform && session.BranchingEnabled);       // only agencies with branches
            _captions[6].Text = platform ? "PLATFORM" : "AGENCY";
            Set(6, p.CompanyName, true);

            int shown = 0;
            foreach (Label caption in _captions) if (caption.Visible) shown++;
            details.Height = shown * _rowHeight;
            btnPassword.Location = new Point(btnPassword.Left, details.Bottom + 28);
            cardPanel.Height = btnPassword.Bottom + 36;
        }

        // A hidden row takes no space
        private void Set(int row, string value, bool visible)
        {
            _values[row].Text = string.IsNullOrWhiteSpace(value) ? "-" : value;
            _captions[row].Visible = visible;
            _values[row].Visible = visible;
            details.RowStyles[row].Height = visible ? _rowHeight : 0;
        }
    }
}