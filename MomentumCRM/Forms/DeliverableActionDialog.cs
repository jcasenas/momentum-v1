using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.Helpers;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    // One production step that needs details: a link, a caption and posting time for each platform, or a reason for sending it back.
    // action: SubmitFootage, SubmitEdit, SubmitCaption, RejectVideo or RejectCaption.
    public class DeliverableActionDialog : FormDialog
    {
        private readonly ProductionClient _client;
        private readonly DeliverableDto _item;
        private readonly string _action;

        private readonly TextBox txtLink = new TextBox { MaxLength = 500, Width = 384 };
        private PlatformCaptionEditor _captions;
        private readonly TextBox txtNote = new TextBox { MaxLength = 500, Multiline = true, Width = 384, Height = 90 };

        public DeliverableActionDialog(ProductionClient client, DeliverableDto item, string action) : base(TitleFor(action))
        {
            _client = client;
            _item = item;
            _action = action;

            string brief = (item.Title ?? item.Brief ?? "").Replace("\r", " ").Replace("\n", " ");
            AddNote(item.CustomerName + ": " + (brief.Length > 120 ? brief.Substring(0, 120) + "..." : brief));

            bool submit = action == "SubmitFootage" || action == "SubmitEdit" || action == "SubmitCaption";
            if (submit && !string.IsNullOrEmpty(item.ReviewNote))
                AddNote("It was sent back because: " + item.ReviewNote);

            if (action == "SubmitFootage") AddField("Link to the raw footage (Drive, Dropbox...)", txtLink);
            else if (action == "SubmitEdit") AddField("Link to the edited video", txtLink);
            else if (action == "SubmitCaption")
            {
                _captions = new PlatformCaptionEditor(item.Platforms);
                AddField(item.Platforms.Count > 1 ? "Captions and posting times" : "Caption and posting time", _captions);
            }
            else
            {
                // reviewing: show what is being reviewed
                string link = action == "RejectVideo" ? item.EditedVideoLink : null;
                if (!string.IsNullOrEmpty(link))
                {
                    var open = new LinkLabel { Text = "Open the edited video", AutoSize = true };
                    open.LinkClicked += (s, e) => LinkUtil.Open(link);
                    AddField("Edited video", open);
                }
                if (action == "RejectCaption")
                {
                    foreach (var p in item.Platforms)
                    {
                        if (string.IsNullOrEmpty(p.Caption)) continue;
                        string when = p.PostAt.HasValue ? " (" + p.PostAt.Value.ToString("MMM d, h:mm tt") + ")" : "";
                        AddNote(p.Platform + when + ": " + p.Caption);
                    }
                }
                AddField("What needs to change (required)", txtNote);
                SaveText = "Send back";
            }

            if (submit) SaveText = "Submit";
        }

        private static string TitleFor(string action)
        {
            switch (action)
            {
                case "SubmitFootage": return "Submit footage";
                case "SubmitEdit": return "Submit edited video";
                case "SubmitCaption": return "Write caption";
                case "RejectVideo": return "Send back for editing";
                default: return "Send back for a new caption";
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
            string note = string.IsNullOrWhiteSpace(txtNote.Text) ? null : txtNote.Text.Trim();

            var result = await _client.ActAsync(_item.DeliverableId, _action, link, null, null, note);
            return result.Success ? null : result.Error;
        }
    }
}