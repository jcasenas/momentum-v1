using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    public partial class ReviewDialog : FormDialog
    {
        private readonly ContentRequestClient _client;
        private readonly ContentRequestDto _request;
        private readonly bool _approve;

        // Notice: No control declarations here! They are in ReviewDialog.Designer.cs

        public ReviewDialog() : this(null, null, false) { } // Designer-only

        public ReviewDialog(ContentRequestClient client, ContentRequestDto request, bool approve)
            : base(approve ? "Approve request" : "Reject request")
        {
            InitializeComponent();
            _client = client;
            _request = request;
            _approve = approve;

            AddNote(request.CustomerName);

            // The whole brief in a box that scrolls, so a long brief never stretches the dialog
            var brief = new TextBox
            {
                Text = request.Brief,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = System.Drawing.Color.White,
                Width = 384,
                Height = 84
            };
            AddField("Brief", brief);

            // This was missing: without it there was nowhere to type the reason
            AddField(approve ? "Note (optional)" : "Reason for rejecting (required)", txtNote);

            SaveText = approve ? "Approve" : "Reject";
        }

        protected override async Task<string> SaveAsync()
        {
            string note = string.IsNullOrWhiteSpace(txtNote.Text) ? null : txtNote.Text.Trim();
            var result = await _client.ReviewAsync(_request.ContentRequestId, _approve, note);
            return result.Success ? null : result.Error;
        }
    }
}