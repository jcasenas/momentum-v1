using System.Threading.Tasks;
using MomentumCRM.domain.entities;
using MomentumCRM.Helpers;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    public partial class TierDialog : FormDialog
    {
        private readonly AgreementClient _client;
        private readonly RetainerTier _existing;

        // Notice: No control declarations here! They are in TierDialog.Designer.cs

        public TierDialog() : this(null, null) { } // Designer-only

        public TierDialog(AgreementClient client, RetainerTier existing) : base(existing == null ? "Add tier" : "Edit tier")
        {
            InitializeComponent();
            _client = client;
            _existing = existing;

            if (existing != null)
            {
                txtName.Text = existing.Name;
                numFee.Value = existing.MonthlyFee;
                numVideos.Value = existing.VideosPerMonth;
                chkActive.Checked = existing.IsActive;
            }
        }

        protected override async Task<string> SaveAsync()
        {
            // The server would answer a blank name with a generic message, so check it here
            if (string.IsNullOrWhiteSpace(txtName.Text)) return "Tier name is required.";

            var x = new RetainerTier
            {
                RetainerTierId = _existing != null ? _existing.RetainerTierId : 0,
                Name = txtName.Text.Trim(),
                MonthlyFee = numFee.Value,
                VideosPerMonth = (int)numVideos.Value,
                IsActive = chkActive.Checked
            };

            if (_existing == null)
            {
                var added = await _client.AddTierAsync(x);
                return added.Success ? null : added.Error;
            }

            var updated = await _client.UpdateTierAsync(x);
            return updated.Success ? null : updated.Error;
        }
    }
}