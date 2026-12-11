using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    public partial class ContractDialog : FormDialog
    {
        private readonly AgreementClient _client;
        private readonly CustomerClient _customers;
        private readonly Contract _existing;

        public ContractDialog() : this(null, null, null) { } // Designer-only

        public ContractDialog(AgreementClient client, CustomerClient customers, Contract existing)
            : base(existing == null ? "Add contract" : "Edit contract")
        {
            InitializeComponent();
            _client = client;
            _customers = customers;
            _existing = existing;

            AddNote(existing == null
                ? "The version is set automatically. Saving an Active contract marks the customer's previous Active contract as Expired."
                : "Version " + existing.Version);

            cboStatus.Items.AddRange(new object[] { "Active", "Expired", "Terminated" });
            cboStatus.SelectedIndex = 0;
            dtpExpiry.Value = DateTime.Today.AddYears(1);
        }

        protected override async Task LoadAsync()
        {
            // Prospects can't have a contract, so they are left out
            var customers = await _customers.ListAsync(null);
            if (!customers.Success) ShowError(customers.Error);
            cboCustomer.DataSource = (customers.Data ?? new List<Customer>())
                .Where(c => c.Status != CustomerStatus.Prospect)
                .OrderBy(c => c.Name)
                .ToList();

            if (_existing != null)
            {
                cboCustomer.SelectedValue = _existing.CustomerId;
                dtpSigned.Value = _existing.SignedDate;
                dtpExpiry.Value = _existing.ExpiryDate;
                cboStatus.SelectedItem = _existing.Status.ToString();
            }
        }

        protected override async Task<string> SaveAsync()
        {
            var x = new Contract
            {
                ContractId = _existing != null ? _existing.ContractId : 0,
                CustomerId = cboCustomer.SelectedValue is int ? (int)cboCustomer.SelectedValue : 0,
                SignedDate = dtpSigned.Value.Date,
                ExpiryDate = dtpExpiry.Value.Date,
                Status = (ContractStatus)Enum.Parse(typeof(ContractStatus), (cboStatus.SelectedItem as string) ?? "Active")
            };

            if (_existing == null)
            {
                var added = await _client.AddContractAsync(x);
                return added.Success ? null : added.Error;
            }

            var updated = await _client.UpdateContractAsync(x);
            return updated.Success ? null : updated.Error;
        }
    }
}