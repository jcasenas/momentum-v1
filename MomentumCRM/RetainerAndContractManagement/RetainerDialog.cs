using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MomentumCRM.Helpers;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    public partial class RetainerDialog : FormDialog
    {
        private readonly AgreementClient _client;
        private readonly PromotionClient _promotionClient = new PromotionClient(App.Api);
        private List<PromotionDto> _promotions = new List<PromotionDto>();
        private bool _loading;
        private readonly CustomerClient _customers;
        private readonly RetainerDto _existing;

        public RetainerDialog() : this(null, null, null) { } // Designer-only

        public RetainerDialog(AgreementClient client, CustomerClient customers, RetainerDto existing)
            : base(existing == null ? "Add retainer" : "Edit retainer")
        {
            InitializeComponent();
            _client = client;
            _customers = customers;
            _existing = existing;

            cboStatus.Items.AddRange(new object[] { "Active", "Paused", "Cancelled" });
            cboStatus.SelectedIndex = 0;

            cboTier.SelectedIndexChanged += (s, e) => { if (!_loading) FillPromotions(SelectedPromotionId()); };
            dtpStart.ValueChanged += (s, e) => { if (!_loading) FillPromotions(SelectedPromotionId()); };
        }

        private int? SelectedPromotionId()
        {
            var p = cboPromotion.SelectedItem as PromotionDto;
            return p != null && p.PromotionId != 0 ? p.PromotionId : (int?)null;
        }

        private void FillPromotions(int? selectId)
        {
            int tierId = cboTier.SelectedValue is int ? (int)cboTier.SelectedValue : 0;
            DateTime start = dtpStart.Value.Date;
            int currentId = _existing != null && _existing.PromotionId.HasValue ? _existing.PromotionId.Value : 0;

            var options = new List<PromotionDto> { new PromotionDto { PromotionId = 0, Name = "(no promotion)" } };
            options.AddRange(_promotions.Where(p =>
                p.PromotionId == currentId
                || (p.IsActive
                    && (p.RetainerTierId == null || p.RetainerTierId == tierId)
                    && p.StartDate.Date <= start && start <= p.EndDate.Date)));

            cboPromotion.Items.Clear();
            cboPromotion.Items.AddRange(options.ToArray());
            PromotionDto pick = selectId.HasValue ? options.FirstOrDefault(p => p.PromotionId == selectId.Value) : null;
            cboPromotion.SelectedItem = pick ?? options[0];
        }

        protected override async Task LoadAsync()
        {
            _loading = true;
            var customers = await _customers.OptionsAsync(false);
            if (!customers.Success) ShowError(customers.Error);
            cboCustomer.DataSource = customers.Data ?? new List<CustomerOption>();

            var tiers = await _client.TiersAsync(false);
            if (!tiers.Success) ShowError(tiers.Error);
            int currentTier = _existing != null ? _existing.RetainerTierId : 0;
            cboTier.DataSource = (tiers.Data ?? new List<TierDto>())
                .Where(t => t.IsActive || t.RetainerTierId == currentTier)
                .ToList();

            if (_existing != null)
            {
                cboCustomer.SelectedValue = _existing.CustomerId;
                cboTier.SelectedValue = _existing.RetainerTierId;
                dtpStart.Value = _existing.StartDate;
                if (_existing.EndDate.HasValue)
                {
                    dtpEnd.Value = _existing.EndDate.Value;
                    dtpEnd.Checked = true;
                }
                cboStatus.SelectedItem = _existing.Status;
            }

            var promotions = await _promotionClient.ListAsync(false);
            if (!promotions.Success) ShowError(promotions.Error);
            _promotions = promotions.Data ?? new List<PromotionDto>();

            _loading = false;
            FillPromotions(_existing != null ? _existing.PromotionId : null);
        }

        protected override async Task<string> SaveAsync()
        {
            var x = new RetainerDto
            {
                RetainerId = _existing != null ? _existing.RetainerId : 0,
                CustomerId = cboCustomer.SelectedValue is int ? (int)cboCustomer.SelectedValue : 0,
                RetainerTierId = cboTier.SelectedValue is int ? (int)cboTier.SelectedValue : 0,
                PromotionId = SelectedPromotionId(),
                StartDate = dtpStart.Value.Date,
                EndDate = dtpEnd.Checked ? (DateTime?)dtpEnd.Value.Date : null,
                Status = cboStatus.SelectedItem as string
            };

            // The end date vs contract expiry check is done by the API; its message shows under the fields

            if (_existing == null)
            {
                var added = await _client.AddRetainerAsync(x);
                return added.Success ? null : added.Error;
            }

            var updated = await _client.UpdateRetainerAsync(x);
            return updated.Success ? null : updated.Error;
        }
    }
}