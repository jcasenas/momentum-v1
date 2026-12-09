using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    // Publish a new version of the terms. Everyone must accept it at their next login.
    public class PublishTermsDialog : FormDialog
    {
        private readonly PlatformClient _client;

        private readonly TextBox txtTitle = new TextBox { MaxLength = 150, Width = 520 };
        private readonly TextBox txtBody = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical, Width = 520, Height = 260, AcceptsReturn = true };

        public PublishTermsDialog(PlatformClient client) : base("Publish new terms")
        {
            _client = client;

            AddField("Title", txtTitle);
            AddField("Terms and conditions", txtBody);
            AddNote("This becomes the newest version. Everyone, in every agency, is asked to accept it at their next login.");

            SaveText = "Publish";
        }

        protected override async Task<string> SaveAsync()
        {
            var result = await _client.PublishTermsAsync(txtTitle.Text.Trim(), txtBody.Text.Trim());
            return result.Success ? null : result.Error;
        }
    }
}