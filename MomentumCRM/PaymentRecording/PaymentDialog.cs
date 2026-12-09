using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    public partial class PaymentDialog : FormDialog
    {
        private readonly PaymentClient _client;
        private readonly PaymentDto _prefill;
        private bool _loading;

        public PaymentDialog() : this(null, null) { } // Designer-only

        public PaymentDialog(PaymentClient client, PaymentDto prefill) : base("Record payment")
        {
            InitializeComponent();
            _client = client;
            _prefill = prefill;

            AddNote("The amount starts as the tier fee minus any promotion. Change it if the customer paid a different amount.");

            dtpPaid.Value = DateTime.Today;
            dtpMonth.Value = prefill != null ? prefill.ForMonth : DateTime.Today;

            cboRetainer.SelectedIndexChanged += CboRetainer_SelectedIndexChanged;
        }

        private void CboRetainer_SelectedIndexChanged(object sender, EventArgs e)
        {
            var option = cboRetainer.SelectedItem as RetainerOptionDto;
            if (!_loading && option != null) SetAmount(option.ExpectedAmount);
        }

        private void SetAmount(decimal amount)
        {
            numAmount.Value = Math.Min(Math.Max(amount, numAmount.Minimum), numAmount.Maximum);
        }

        protected override async Task LoadAsync()
        {
            _loading = true;

            var options = await _client.RetainerOptionsAsync();
            if (!options.Success) ShowError(options.Error);
            var list = options.Data ?? new List<RetainerOptionDto>();
            cboRetainer.DataSource = list;

            if (_prefill != null)
            {
                cboRetainer.SelectedItem = list.FirstOrDefault(o => o.Id == _prefill.RetainerId);
                SetAmount(_prefill.Amount);
            }
            else if (list.Count > 0)
            {
                SetAmount(list[0].ExpectedAmount);
            }

            _loading = false;
        }

        protected override async Task<string> SaveAsync()
        {
            var option = cboRetainer.SelectedItem as RetainerOptionDto;

            var x = new PaymentDto
            {
                RetainerId = option != null ? option.Id : 0,
                ForMonth = new DateTime(dtpMonth.Value.Year, dtpMonth.Value.Month, 1),
                Amount = numAmount.Value,
                PaidDate = dtpPaid.Value.Date
            };

            var result = await _client.RecordAsync(x);
            return result.Success ? null : result.Error;
        }
    }
}