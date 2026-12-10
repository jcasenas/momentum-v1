using System.Threading.Tasks;
using MomentumCRM.domain.entities;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    public partial class ReviewDialog : FormDialog
    {
        private readonly ContentRequestClient _client;
        private readonly ContentRequest _request;
        private readonly bool _approve;

        // Notice: No control declarations here! They are in ReviewDialog.Designer.cs

        public ReviewDialog() : this(null, null, false) { } // Designer-only

        public ReviewDialog(ContentRequestClient client, ContentRequest request, bool approve)
            : base(approve ? "Approve request" : "Reject request")
        {
            InitializeComponent();
            _client = client;
            _request = request;
            _approve = approve;

            string brief = request.Brief.Length > 140 ? request.Brief.Substring(0, 140) + "..." : request.Brief;
            AddNote((request.CustomerName ?? "") + ": " + brief);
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