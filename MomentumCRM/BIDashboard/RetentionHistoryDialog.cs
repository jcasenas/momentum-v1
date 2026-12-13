using System;
using System.Collections.Generic;
using System.ComponentModel;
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
    // The customer actions history (Admin and Manager, from the Dashboard): every promotion offered or taken back through
    // Open Retention, with the reason, who did it and when. An Admin sees every customer; a Manager their own.
    public partial class RetentionHistoryDialog : Form
    {
        private RetentionClient _client;
        private List<RetentionAction> _all = new List<RetentionAction>();
        private bool _settingUp;

        public RetentionHistoryDialog()
        {
            InitializeComponent();

            lblTitle.ForeColor = Theme.InkBlue;
            lblTitle.Font = F.B(16f);
            lblSubtitle.ForeColor = Theme.StormBlue;
            lblSubtitle.Font = F.R(9.5f);
            lblSearch.ForeColor = Theme.StormBlue;
            lblSearch.Font = F.M(9f);
            txtSearch.Font = F.R(9.5f);
            cboAction.Font = F.R(9.5f);
            lblSummary.ForeColor = Theme.StormBlue;
            lblSummary.Font = F.R(9f);

            grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.LightPeriwinkle;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Navy;
            grid.ColumnHeadersDefaultCellStyle.Font = F.M(8.5f);
            grid.DefaultCellStyle.ForeColor = Theme.InkBlue;
            grid.DefaultCellStyle.SelectionBackColor = Theme.Frost;
            grid.DefaultCellStyle.SelectionForeColor = Theme.InkBlue;
            grid.GridColor = Theme.Frost;
            // long reasons wrap and the row grows so the whole text shows
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.DefaultCellStyle.Padding = new Padding(0, 4, 0, 4);
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            _client = new RetentionClient(App.Api);
            lblSubtitle.Text = App.Session.Role == "Admin"
                ? "Every promotion offered or taken back through Open Retention, and why."
                : "Promotions offered or taken back for the customers you handle, and why.";

            foreach (string column in new[] { "When", "Customer", "Action", "Promotion", "Reason", "By" })
                grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = column.ToUpper(), SortMode = DataGridViewColumnSortMode.NotSortable });
            grid.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            grid.Columns[4].MinimumWidth = 260;

            cboAction.Items.AddRange(new object[] { "All actions", "Offered", "Removed", "Emailed", "Email failed" });
            cboAction.SelectedIndex = 0;
            cboAction.SelectedIndexChanged += (s, e) => { if (!_settingUp) ApplyFilter(); };
            txtSearch.TextChanged += (s, e) => { if (!_settingUp) ApplyFilter(); };
            btnRefresh.Click += async (s, e) => await LoadAsync();
            btnClose.Click += (s, e) => Close();
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (_client != null) await LoadAsync();
        }

        private async Task LoadAsync()
        {
            lblSummary.Text = "Loading...";
            var result = await _client.HistoryAsync(App.BranchId);
            if (IsDisposed) return;

            if (!result.Success || result.Data == null)
            {
                lblSummary.Text = "The history could not be loaded. " + result.Error;
                return;
            }

            _all = result.Data;
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string term = txtSearch.Text.Trim();
            string action = cboAction.SelectedIndex > 0 ? cboAction.SelectedItem as string : null;

            var shown = _all.Where(a =>
                (action == null || Label(a.ActionType) == action) &&
                (term.Length == 0 ||
                 Has(a.CustomerName, term) || Has(a.PromotionName, term) || Has(a.Reason, term) || Has(a.PerformedByName, term))).ToList();

            grid.SuspendLayout();
            grid.Rows.Clear();
            foreach (RetentionAction a in shown)
            {
                string when = DateTime.SpecifyKind(a.PerformedAt, DateTimeKind.Utc).ToLocalTime().ToString("MMM d, yyyy h:mm tt");
                string promotion = string.IsNullOrEmpty(a.PromotionName) ? "" : a.PromotionName + " (" + a.PercentOff.ToString("0.##") + "% off)";
                grid.Rows.Add(when, a.CustomerName, Label(a.ActionType), promotion, a.Reason, a.PerformedByName);
            }
            grid.ClearSelection();
            grid.ResumeLayout();

            lblSummary.Text = _all.Count == 0
                ? "No actions yet. They appear here when a promotion is offered or removed in Open Retention."
                : shown.Count == _all.Count ? _all.Count + (_all.Count == 1 ? " action" : " actions")
                                            : "Showing " + shown.Count + " of " + _all.Count + " actions";
        }

        private static string Label(RetentionActionType type)
        {
            return type == RetentionActionType.EmailFailed ? "Email failed" : type.ToString();
        }

        private static bool Has(string text, string term)
        {
            return text != null && text.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}