using System;
using System.Collections.Generic;
using System.Drawing;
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
    public partial class InteractionDialog : DialogBase
    {
        private static readonly string[] StatusNames = { "Open", "In Progress", "Resolved" };

        private readonly InteractionClient _client;
        private readonly InteractionKind _kind;
        private readonly CustomerInteraction _existing;

        public InteractionDialog() : this(null, InteractionKind.Inquiry, null) { } // Designer-only

        public InteractionDialog(InteractionClient client, InteractionKind kind, CustomerInteraction existing)
        {
            InitializeComponent();
            _client = client;
            _kind = kind;
            _existing = existing;

            string word = kind.ToString().ToLower();
            Text = (existing == null ? "Add " : "Edit ") + word;
            lblTitle.Text = Text;

            // Only Feedback gets a rating
            if (_kind != InteractionKind.Feedback)
            {
                lblRating.Visible = false;
                numRating.Visible = false;
            }

            cboStatus.Items.AddRange(StatusNames);
            cboStatus.SelectedItem = "Open";
            cboStatus.SelectedIndexChanged += (s, e) =>
            {
                txtNote.Enabled = (cboStatus.SelectedItem as string) == "Resolved";
                if (!txtNote.Enabled) txtNote.Clear();
            };

            AcceptButton = btnSave;
            CancelButton = btnCancel;
            btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
            btnSave.Click += async (s, e) => await RunAsync(SaveAsync);
            Load += async (s, e) => await RunAsync(LoadAsync);
        }

        private async Task LoadAsync()
        {
            var customers = await _client.CustomerOptionsAsync(_kind);
            if (!IsAlive) return;
            if (!customers.Success) lblError.Text = customers.Error;
            cboCustomer.DataSource = customers.Data ?? new List<Customer>();

            if (_existing != null)
            {
                cboCustomer.SelectedValue = _existing.CustomerId;
                cboStatus.SelectedItem = _existing.Status == InteractionStatus.InProgress ? "In Progress" : _existing.Status.ToString();
                txtSubject.Text = _existing.Subject;
                txtDetails.Text = _existing.Details ?? "";
                if (_existing.Rating.HasValue) numRating.Value = _existing.Rating.Value;
                txtNote.Text = _existing.ResolutionNote ?? "";
            }
        }

        private async Task SaveAsync()
        {
            lblError.Text = "";

            var x = new CustomerInteraction();
            if (_existing != null) x.InteractionId = _existing.InteractionId;
            x.CustomerId = cboCustomer.SelectedValue is int ? (int)cboCustomer.SelectedValue : 0;
            x.Subject = txtSubject.Text.Trim();
            if (x.Subject.Length == 0)
            {
                lblError.Text = "Subject is required.";
                txtSubject.Focus();
                return;
            }
            x.Details = string.IsNullOrWhiteSpace(txtDetails.Text) ? null : txtDetails.Text.Trim();

            // Only save the rating if it's Feedback
            x.Rating = _kind == InteractionKind.Feedback ? (int)numRating.Value : (int?)null;

            string status = cboStatus.SelectedItem as string;
            x.Status = (InteractionStatus)Enum.Parse(typeof(InteractionStatus), (status ?? "Open").Replace(" ", ""));
            x.ResolutionNote = string.IsNullOrWhiteSpace(txtNote.Text) ? null : txtNote.Text.Trim();

            btnSave.Enabled = false;
            bool ok;
            string error;
            if (_existing == null)
            {
                var result = await _client.AddAsync(_kind, x);
                ok = result.Success;
                error = result.Error;
            }
            else
            {
                var result = await _client.UpdateAsync(_kind, x);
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