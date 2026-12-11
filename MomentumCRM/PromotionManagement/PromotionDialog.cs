using MomentumCRM.domain.entities;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MomentumCRM.Forms
{
    public partial class PromotionDialog : FormDialog
    {
        private readonly PromotionClient _client;
        private readonly AgreementClient _agreements;
        private readonly Promotion _existing;

        public PromotionDialog() : this(null, null, null) { } // Designer-only

        public PromotionDialog(PromotionClient client, AgreementClient agreements, Promotion existing)
            : base(existing == null ? "Add promotion" : "Edit promotion")
        {
            InitializeComponent();
            _client = client;
            _agreements = agreements;
            _existing = existing;

            dtpEnd.Value = DateTime.Today.AddMonths(3);

            if (existing != null)
            {
                txtName.Text = existing.Name;
                numPercent.Value = existing.PercentOff;
                dtpStart.Value = existing.StartDate;
                dtpEnd.Value = existing.EndDate;
                chkActive.Checked = existing.IsActive;
            }
        }

        protected override async Task LoadAsync()
        {
            var tiers = await _agreements.TiersAsync(false);
            if (!tiers.Success) ShowError(tiers.Error);

            var list = new List<RetainerTier> { new RetainerTier { RetainerTierId = 0, Name = "All tiers" } };
            list.AddRange(tiers.Data ?? new List<RetainerTier>());
            cboTier.DataSource = list;

            if (_existing != null && _existing.RetainerTierId.HasValue)
                cboTier.SelectedValue = _existing.RetainerTierId.Value;
        }

        protected override async Task<string> SaveAsync()
        {
            // The server would answer a blank name with a generic message, so check it here
            if (string.IsNullOrWhiteSpace(txtName.Text)) return "Promotion name is required.";

            int tierId = cboTier.SelectedValue is int ? (int)cboTier.SelectedValue : 0;
            var x = new Promotion
            {
                PromotionId = _existing != null ? _existing.PromotionId : 0,
                Name = txtName.Text.Trim(),
                PercentOff = numPercent.Value,
                StartDate = dtpStart.Value.Date,
                EndDate = dtpEnd.Value.Date,
                RetainerTierId = tierId == 0 ? (int?)null : tierId,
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