using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.domain.entities;
using MomentumCRM.Helpers;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    // One production step done by Staff that needs details: a link, or a caption and posting time for each platform.
    // action: SubmitFootage, SubmitEdit or SubmitCaption. Sending a deliverable back is in DeliverableReviewDialog.
    public class DeliverableActionDialog : FormDialog
    {
        private readonly ProductionClient _client;
        private readonly Deliverable _item;
        private readonly string _action;

        private readonly TextBox txtLink = new TextBox { MaxLength = 500, Width = 384 };
        private PlatformCaptionEditor _captions;

        public DeliverableActionDialog(ProductionClient client, Deliverable item, string action) : base(TitleFor(action))
        {
            _client = client;
            _item = item;
            _action = action;

            string brief = (item.Title ?? item.Brief ?? "").Replace("\r", " ").Replace("\n", " ");
            AddNote(item.CustomerName + ": " + (brief.Length > 120 ? brief.Substring(0, 120) + "..." : brief));

            if (!string.IsNullOrEmpty(item.ReviewNote))
                AddNote("It was sent back because: " + item.ReviewNote);

            if (action == "SubmitFootage") AddField("Link to the raw footage (Drive, Dropbox...)", txtLink);
            else if (action == "SubmitEdit") AddField("Link to the edited video", txtLink);
            else
            {
                _captions = new PlatformCaptionEditor(item.Platforms);
                AddField(item.Platforms.Count > 1 ? "Captions and posting times" : "Caption and posting time", _captions);
            }

            SaveText = "Submit";
        }

        private static string TitleFor(string action)
        {
            switch (action)
            {
                case "SubmitFootage": return "Submit footage";
                case "SubmitEdit": return "Submit edited video";
                default: return "Write caption";
            }
        }

        protected override async Task<string> SaveAsync()
        {
            if (_action == "SubmitCaption")
            {
                var written = await _client.SubmitCaptionAsync(_item.DeliverableId, _captions.Entries());
                return written.Success ? null : written.Error;
            }

            string link = string.IsNullOrWhiteSpace(txtLink.Text) ? null : txtLink.Text.Trim();
            var result = await _client.ActAsync(_item.DeliverableId, _action, link, null);
            return result.Success ? null : result.Error;
        }
    }
}