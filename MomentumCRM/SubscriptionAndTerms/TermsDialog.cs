using MomentumCRM.Helpers;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MomentumCRM.Forms
{
    public partial class TermsDialog : DialogBase
    {
        private readonly SubscriptionClient _client;

        public TermsDialog() : this(null) { } // Designer-only

        public TermsDialog(SubscriptionClient client)
        {
            InitializeComponent();
            _client = client;

            // Apply theme at runtime
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10.5f);
            lblTitle.ForeColor = ColorTranslator.FromHtml("#0A122C");
            lblTitle.Font = new Font("Segoe UI", 15f, FontStyle.Bold);

            lblVersionCaption.ForeColor = ColorTranslator.FromHtml("#68759C");
            lblBodyCaption.ForeColor = ColorTranslator.FromHtml("#68759C");
            lblConfirmCaption.ForeColor = ColorTranslator.FromHtml("#68759C");
            lblError.ForeColor = ColorTranslator.FromHtml("#B4363C");

            btnSave.Kind = ButtonKind.Primary;
            btnCancel.Kind = ButtonKind.Outline;

            AcceptButton = btnSave;
            CancelButton = btnCancel;
            btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
            btnSave.Click += async (s, e) => await RunAsync(SaveAsync);
            Load += async (s, e) => await RunAsync(LoadAsync);
        }

        private async Task LoadAsync()
        {
            var result = await _client.LatestTermsAsync();
            if (!IsAlive) return;
            if (!result.Success || result.Data == null)
            {
                lblError.Text = result.Error;
                return;
            }

            lblVersion.Text = result.Data.Title + " (version " + result.Data.Version + ", published " + result.Data.PublishedAt.ToString("MMM d, yyyy") + ")";
            txtBody.Text = result.Data.Body;
            txtBody.SelectionStart = 0;
            txtBody.SelectionLength = 0;
        }

        private async Task SaveAsync()
        {
            lblError.Text = "";

            if (!chkAgree.Checked)
            {
                lblError.Text = "Tick the box to accept the terms.";
                return;
            }

            btnSave.Enabled = false;
            var result = await _client.AcceptTermsAsync();
            if (!IsAlive) return;
            btnSave.Enabled = true;

            if (!result.Success)
            {
                lblError.Text = result.Error;
                return;
            }

            DialogResult = DialogResult.OK;
        }
    }
}