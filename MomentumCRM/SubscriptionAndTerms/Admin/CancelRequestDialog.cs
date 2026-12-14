using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.domain.entities;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    // The agency Admin asks to cancel. Access stays until the end of the paid period.
    public class CancelRequestDialog : FormDialog
    {
        private readonly SubscriptionRequestClient _client;
        private readonly TextBox txtReason = new TextBox { Multiline = true, Width = 384, Height = 90, MaxLength = 500 };

        public CancelRequestDialog(SubscriptionRequestClient client, CompanySubscription current) : base("Request cancellation")
        {
            _client = client;

            AddNote("Your agency keeps full access until " + current.EndDate.ToString("MMM d, yyyy")
                    + ", the end of the period you paid for. After that nobody can log in unless the system administrator renews the subscription.");
            AddField("Why are you cancelling?", txtReason);
            AddNote("The system administrator reviews your request. You can withdraw it while it is waiting.");

            SaveText = "Send request";
        }

        protected override Task LoadAsync()
        {
            return Task.CompletedTask;
        }

        protected override async Task<string> SaveAsync()
        {
            if (txtReason.Text.Trim().Length == 0) return "Tell us why you are cancelling.";

            var result = await _client.RequestCancellationAsync(txtReason.Text.Trim());
            return result.Success ? null : result.Error;
        }
    }
}