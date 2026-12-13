using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.domain.entities;
using MomentumCRM.Helpers;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    // Open Retention (Admin and Manager): the customers a chart says are at risk (overdue payments, contracts about to end),
    // each with the data that puts them there. The Admin picks a promotion that fits the customer's tier and offers it.
    // The data behind the offer is saved with it, so every promotion has a reason.
    public partial class RetentionDialog : Form
    {
        private readonly ChartInsight _insight;
        private RetentionClient _client;
        private PromotionClient _promotions;
        private List<Retainer> _retainers = new List<Retainer>();
        private List<Promotion> _active = new List<Promotion>();
        private bool _settingUp;
        private readonly HashSet<int> _fromRetention = new HashSet<int>();   // retainers whose current promotion was offered here

        // True once an offer went through, so the Dashboard reloads
        public bool Offered { get; private set; }

        public RetentionDialog()   // Designer-only
        {
            InitializeComponent();

            lblTitle.ForeColor = Theme.InkBlue;
            lblTitle.Font = F.B(16f);
            lblSubtitle.ForeColor = Theme.StormBlue;
            lblSubtitle.Font = F.R(9.5f);
            lblCustomer.ForeColor = Theme.InkBlue;
            lblCustomer.Font = F.B(12f);
            lblBasisHeading.ForeColor = lblPromoHeading.ForeColor = lblRemoveHeading.ForeColor = Theme.StormBlue;
            lblBasisHeading.Font = lblPromoHeading.Font = lblRemoveHeading.Font = F.M(9f);
            txtRemoveReason.Font = F.R(9.5f);
            txtBasis.Font = F.R(9.5f);
            cboPromotion.Font = F.R(10f);
            lblPreview.ForeColor = Theme.InkBlue;
            lblPreview.Font = F.R(9.5f);
            lblStatus.ForeColor = Theme.StormBlue;
            lblStatus.Font = F.R(9f);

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
        }

        public RetentionDialog(ChartInsight insight) : this()
        {
            _insight = insight;
            _client = new RetentionClient(App.Api);
            _promotions = new PromotionClient(App.Api);
            Text = "Open Retention";
            lblTitle.Text = "Open Retention";
            lblSubtitle.Text = "From \"" + insight.Title + "\". Each offer is saved with the data that is its reason.";

            foreach (string column in new[] { "Customer", "Tier", "Monthly fee", "Current promotion", "Why at risk" })
                grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = column.ToUpper(), SortMode = DataGridViewColumnSortMode.NotSortable });
            grid.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            grid.SelectionChanged += (s, e) => { if (!_settingUp) ShowSelected(); };

            cboPromotion.SelectedIndexChanged += (s, e) => { if (!_settingUp) ShowPreview(); };
            btnOffer.Click += async (s, e) => await OfferAsync();
            btnRemove.Click += async (s, e) => await RemoveAsync();
            btnClose.Click += (s, e) => Close();
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (_insight != null) await LoadAsync();
        }

        private async Task LoadAsync()
        {
            lblStatus.Text = "Loading customers...";
            var retainers = await _client.RetainersAsync(App.BranchId);
            var promotions = await _promotions.ListAsync(true);
            if (IsDisposed) return;

            if (!retainers.Success || retainers.Data == null)
            {
                lblStatus.Text = "The customers could not be loaded. " + retainers.Error;
                return;
            }

            _active = promotions.Success && promotions.Data != null ? promotions.Data : new List<Promotion>();

            // Only customers the chart flagged; the flag's text is the basis of the offer
            _retainers = retainers.Data.Where(r => _insight.AtRisk.ContainsKey(r.CustomerId)).ToList();
            _fromRetention.Clear();
            foreach (Retainer x in _retainers)
                if (x.PromotionId != null && !string.IsNullOrEmpty(x.PromotionReason)) _fromRetention.Add(x.RetainerId);

            foreach (Retainer r in _retainers) r.PromotionReason = _insight.AtRisk[r.CustomerId];

            _settingUp = true;
            grid.Rows.Clear();
            foreach (Retainer r in _retainers)
                grid.Rows.Add(r.CustomerName, r.TierName, "PHP " + Convert.ToDecimal(r.MonthlyFee).ToString("N2"),
                              string.IsNullOrEmpty(r.PromotionName) ? "None" : r.PromotionName + " (" + Convert.ToDecimal(r.PercentOff).ToString("0.##") + "%)",
                              r.PromotionReason);
            grid.ClearSelection();
            _settingUp = false;

            lblStatus.Text = _retainers.Count == 0
                ? "No at-risk customer with an Active retainer to show."
                : _retainers.Count + (_retainers.Count == 1 ? " customer" : " customers") + " at risk. Pick one to offer a promotion.";
            if (_retainers.Count > 0) grid.Rows[0].Selected = true;
            ShowSelected();
        }

        private Retainer Selected()
        {
            if (grid.SelectedRows.Count == 0) return null;
            int i = grid.SelectedRows[0].Index;
            return i >= 0 && i < _retainers.Count ? _retainers[i] : null;
        }

        private void ShowSelected()
        {
            Retainer r = Selected();
            _settingUp = true;
            cboPromotion.DataSource = null;

            if (r == null)
            {
                lblCustomer.Text = "Select a customer";
                txtBasis.Text = "";
                lblPreview.Text = "";
                btnOffer.Enabled = false;
                btnRemove.Enabled = false;
                _settingUp = false;
                return;
            }

            lblCustomer.Text = r.CustomerName;
            txtBasis.Text = r.PromotionReason;
            btnRemove.Enabled = _fromRetention.Contains(r.RetainerId);

            // Active, in its dates, for this tier (or every tier), and not the one the customer already has
            DateTime today = DateTime.Today;
            var fits = _active.Where(p => p.IsActive && !p.IsArchived
                                          && p.StartDate.Date <= today && p.EndDate.Date >= today
                                          && (p.RetainerTierId == null || p.RetainerTierId == r.RetainerTierId)
                                          && p.PromotionId != r.PromotionId)
                              .OrderByDescending(p => p.PercentOff).ToList();
            cboPromotion.DataSource = fits;
            _settingUp = false;

            btnOffer.Enabled = fits.Count > 0;
            if (fits.Count == 0) lblPreview.Text = "No active promotion fits this customer's tier right now. Add one in Promotions.";
            else ShowPreview();
        }

        private void ShowPreview()
        {
            Retainer r = Selected();
            Promotion p = cboPromotion.SelectedItem as Promotion;
            if (r == null || p == null) { lblPreview.Text = ""; return; }

            decimal fee = Convert.ToDecimal(r.MonthlyFee);
            decimal now = Math.Round(fee * (1 - Convert.ToDecimal(r.PercentOff) / 100m), 2);
            decimal after = Math.Round(fee * (1 - p.PercentOff / 100m), 2);
            lblPreview.Text = "Monthly fee: PHP " + now.ToString("N2") + " now, PHP " + after.ToString("N2") + " with " + p.PercentOff.ToString("0.##") + "% off.";
        }

        // Takes back a promotion that was offered here; the retainer goes back to the full fee
        private async Task RemoveAsync()
        {
            Retainer r = Selected();
            if (r == null || !_fromRetention.Contains(r.RetainerId)) return;

            string why = txtRemoveReason.Text.Trim();
            if (why.Length == 0)
            {
                MessageBox.Show(this, "Say why you are removing it. The reason is saved in the customer actions history.", "Open Retention");
                txtRemoveReason.Focus();
                return;
            }

            string question = "Remove " + r.PromotionName + " from " + r.CustomerName + "'s retainer?\n\nTheir monthly fee goes back to PHP "
                              + Convert.ToDecimal(r.MonthlyFee).ToString("N2") + " right away. The customer is not emailed.";
            if (MessageBox.Show(this, question, "Open Retention", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            btnRemove.Enabled = false;
            var result = await _client.RemoveAsync(r.RetainerId, why);
            if (IsDisposed) return;

            if (!result.Success)
            {
                MessageBox.Show(this, result.Error, "Open Retention");
                btnRemove.Enabled = true;
                return;
            }

            Offered = true;   // the monthly target changed, so the Dashboard reloads
            txtRemoveReason.Text = "";
            string note = "Removed the promotion from " + r.CustomerName + ". ";
            await LoadAsync();
            lblStatus.Text = note + " " + lblStatus.Text;
        }

        private async Task OfferAsync()
        {
            Retainer r = Selected();
            Promotion p = cboPromotion.SelectedItem as Promotion;
            if (r == null || p == null) return;

            decimal fee = Convert.ToDecimal(r.MonthlyFee);
            decimal now = Math.Round(fee * (1 - Convert.ToDecimal(r.PercentOff) / 100m), 2);
            decimal after = Math.Round(fee * (1 - p.PercentOff / 100m), 2);
            string question = "Apply \"" + p + "\" to " + r.CustomerName + "'s retainer now?\n\nTheir monthly fee changes from PHP " + now.ToString("N2")
                              + " to PHP " + after.ToString("N2") + " right away.\n\nReason: " + r.PromotionReason
                              + "\n\nThey are emailed about it if they have an email on record. You can remove it afterwards with Remove promotion.";
            if (MessageBox.Show(this, question, "Open Retention", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            btnOffer.Enabled = false;
            var result = await _client.OfferAsync(new Retainer { RetainerId = r.RetainerId, PromotionId = p.PromotionId, PromotionReason = r.PromotionReason });
            if (IsDisposed) return;

            if (!result.Success)
            {
                MessageBox.Show(this, result.Error, "Open Retention");
                btnOffer.Enabled = true;
                return;
            }

            Offered = true;

            // The offer is saved; telling the customer is a separate step, so a failed email never undoes it
            var mail = await _client.EmailAsync(r.RetainerId);
            if (IsDisposed) return;
            string note = "Offered " + p.Name + " to " + r.CustomerName + ". "
                          + (mail.Success ? "They were emailed." : "The email was not sent: " + mail.Error);

            await LoadAsync();
            lblStatus.Text = note + "  " + lblStatus.Text;
        }
    }
}