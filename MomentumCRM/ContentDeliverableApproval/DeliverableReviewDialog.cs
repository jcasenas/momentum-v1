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
    // The Manager or Admin sends a deliverable back and says what needs to change.
    // action: RejectVideo (back to editing) or RejectCaption (back to the social media manager).
    public class DeliverableReviewDialog : FormDialog
    {
        private readonly ProductionClient _client;
        private readonly Deliverable _item;
        private readonly string _action;

        private readonly TextBox txtNote = new TextBox { MaxLength = 500, Multiline = true, Width = 384, Height = 90 };

        public DeliverableReviewDialog(ProductionClient client, Deliverable item, string action)
            : base(action == "RejectVideo" ? "Send back for editing" : "Send back for a new caption")
        {
            _client = client;
            _item = item;
            _action = action;

            string brief = (item.Title ?? item.Brief ?? "").Replace("\r", " ").Replace("\n", " ");
            AddNote(item.CustomerName + ": " + (brief.Length > 120 ? brief.Substring(0, 120) + "..." : brief));

            // show what is being reviewed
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

        protected override async Task<string> SaveAsync()
        {
            string note = string.IsNullOrWhiteSpace(txtNote.Text) ? null : txtNote.Text.Trim();
            var result = await _client.ActAsync(_item.DeliverableId, _action, null, note);
            return result.Success ? null : result.Error;
        }
    }
}