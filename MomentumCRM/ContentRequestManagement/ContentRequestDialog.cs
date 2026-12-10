using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    public partial class ContentRequestDialog : FormDialog
    {
        private readonly ContentRequestClient _client;
        private readonly ContentRequest _existing;

        public ContentRequestDialog() : this(null, null) { } // Designer-only

        public ContentRequestDialog(ContentRequestClient client, ContentRequest existing)
            : base(existing == null ? "New request" : existing.Status == ContentRequestStatus.Rejected ? "Edit and resubmit" : "Edit request")
        {
            InitializeComponent();
            _client = client;
            _existing = existing;

            if (existing != null)
            {
                txtBrief.Text = existing.Brief;
                var suggested = (existing.Platforms ?? new List<ContentRequestPlatform>()).Select(p => p.Platform.ToString()).ToList();
                foreach (var box in pnlPlatforms.Controls.OfType<CheckBox>())
                    box.Checked = suggested.Contains((string)box.Tag);
                if (existing.DueDate.HasValue && existing.DueDate.Value.Date >= DateTime.Today)
                {
                    dtpDue.Value = existing.DueDate.Value;
                    dtpDue.Checked = true;
                }
                if (existing.Status == ContentRequestStatus.Rejected && !string.IsNullOrEmpty(existing.ReviewNote))
                    AddNote("Rejected because: " + existing.ReviewNote);
            }
        }

        protected override async Task LoadAsync()
        {
            var customers = await _client.CustomersAsync();
            if (!customers.Success) ShowError(customers.Error);
            cboCustomer.DataSource = customers.Data ?? new List<Customer>();

            if (_existing != null) cboCustomer.SelectedValue = _existing.CustomerId;
        }

        protected override async Task<string> SaveAsync()
        {
            var x = new ContentRequest
            {
                ContentRequestId = _existing != null ? _existing.ContentRequestId : 0,
                CustomerId = cboCustomer.SelectedValue is int ? (int)cboCustomer.SelectedValue : 0,
                Brief = txtBrief.Text.Trim(),
                DueDate = dtpDue.Checked ? (DateTime?)dtpDue.Value.Date : null,
                Platforms = pnlPlatforms.Controls.OfType<CheckBox>().Where(b => b.Checked)
                    .Select(b => new ContentRequestPlatform { Platform = (MomentumCRM.domain.enums.Platform)Enum.Parse(typeof(MomentumCRM.domain.enums.Platform), (string)b.Tag) })
                    .ToList()
            };

            if (_existing == null)
            {
                var added = await _client.CreateAsync(x);
                return added.Success ? null : added.Error;
            }

            var updated = await _client.UpdateAsync(x);
            return updated.Success ? null : updated.Error;
        }
    }
}