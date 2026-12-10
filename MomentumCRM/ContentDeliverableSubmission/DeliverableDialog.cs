using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    // Assign the production team for an approved request: the platforms (tick one or more), title and who films, edits and writes the captions.
    // Pass the request when it comes from the Approved tab, or a deliverable to change its team.
    public class DeliverableDialog : FormDialog
    {
        private static readonly string[] Platforms = { "TikTok", "Instagram", "Facebook", "YouTube", "Other" };

        private readonly ProductionClient _client;
        private readonly ContentRequestClient _requests;
        private readonly Deliverable _existing;
        private readonly ContentRequest _request;

        private readonly ComboBox cboRequest = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 384 };
        private readonly FlowLayoutPanel pnlPlatforms = new FlowLayoutPanel { Width = 384, Height = 56, WrapContents = true };
        private readonly TextBox txtTitle = new TextBox { MaxLength = 150, Width = 384 };
        private readonly ComboBox cboVideographer = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 384, DisplayMember = "FullName", ValueMember = "EmployeeId" };
        private readonly ComboBox cboEditor = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 384, DisplayMember = "FullName", ValueMember = "EmployeeId" };
        private readonly ComboBox cboSocial = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 384, DisplayMember = "FullName", ValueMember = "EmployeeId" };

        public DeliverableDialog(ProductionClient client, ContentRequestClient requests, Deliverable existing, ContentRequest request)
            : base(existing == null ? "Add deliverable" : "Edit deliverable")
        {
            _client = client;
            _requests = requests;
            _existing = existing;
            _request = request;

            if (existing != null || request != null)
            {
                string customer = existing != null ? existing.CustomerName : request.CustomerName;
                string brief = existing != null ? existing.Brief : request.Brief;
                AddNote(customer + ": " + (brief.Length > 140 ? brief.Substring(0, 140) + "..." : brief));
            }
            else
            {
                AddField("Approved request", cboRequest);
            }

            foreach (string name in Platforms)
                pnlPlatforms.Controls.Add(new CheckBox { Text = name, Tag = name, AutoSize = true, Margin = new Padding(0, 0, 14, 4) });
            AddField("Platforms (tick every platform it will be posted on)", pnlPlatforms);
            AddField("Title (optional, for example \"Morning routine - part 1\")", txtTitle);
            AddField("Videographer (films it)", cboVideographer);
            AddField("Editor (edits it)", cboEditor);
            AddField("Social media manager (writes the caption and posts)", cboSocial);

            if (existing != null)
            {
                Tick(existing.Platforms.Select(p => p.Platform.ToString()));
                txtTitle.Text = existing.Title ?? "";
            }
            else if (request != null)
            {
                Tick(request.Platforms.Select(p => p.Platform.ToString()));      // the brief's suggestion, which can be changed
            }

            cboRequest.SelectedIndexChanged += (s, e) =>
            {
                var picked = cboRequest.SelectedItem as ContentRequest;
                if (picked != null) Tick(picked.Platforms.Select(p => p.Platform.ToString()));
            };
        }

        private void Tick(IEnumerable<string> names)
        {
            var wanted = new HashSet<string>(names ?? new List<string>());
            foreach (CheckBox box in pnlPlatforms.Controls.OfType<CheckBox>())
                box.Checked = wanted.Contains((string)box.Tag);
        }

        private List<DeliverablePlatform> TickedPlatforms()
        {
            // keep the captions already written for platforms that stay ticked
            return pnlPlatforms.Controls.OfType<CheckBox>()
                .Where(b => b.Checked)
                .Select(b => new DeliverablePlatform { Platform = (MomentumCRM.domain.enums.Platform)Enum.Parse(typeof(MomentumCRM.domain.enums.Platform), (string)b.Tag) })
                .ToList();
        }

        protected override async Task LoadAsync()
        {
            var staff = await _client.StaffAsync();
            if (!staff.Success) ShowError(staff.Error);
            List<Employee> all = staff.Data ?? new List<Employee>();

            cboVideographer.DataSource = all.Where(s => s.StaffType == StaffType.Videographer).ToList();
            cboEditor.DataSource = all.Where(s => s.StaffType == StaffType.Editor).ToList();
            cboSocial.DataSource = all.Where(s => s.StaffType == StaffType.SocialMediaManager).ToList();

            if (_existing != null)
            {
                cboVideographer.SelectedValue = _existing.VideographerId;
                cboEditor.SelectedValue = _existing.EditorId;
                cboSocial.SelectedValue = _existing.SocialMediaManagerId;
            }

            if (_existing == null && _request == null)
            {
                var requests = await _requests.ListAsync(null);
                if (!requests.Success) ShowError(requests.Error);
                cboRequest.Items.AddRange((requests.Data ?? new List<ContentRequest>()).Where(r => r.Status == ContentRequestStatus.Approved).ToArray());
                if (cboRequest.Items.Count > 0) cboRequest.SelectedIndex = 0;
            }
        }

        protected override async Task<string> SaveAsync()
        {
            var picked = cboRequest.SelectedItem as ContentRequest;
            var x = new Deliverable
            {
                DeliverableId = _existing != null ? _existing.DeliverableId : 0,
                ContentRequestId = _existing != null ? _existing.ContentRequestId : _request != null ? _request.ContentRequestId : picked != null ? picked.ContentRequestId : 0,
                Platforms = TickedPlatforms(),
                Title = string.IsNullOrWhiteSpace(txtTitle.Text) ? null : txtTitle.Text.Trim(),
                VideographerId = cboVideographer.SelectedValue is int ? (int)cboVideographer.SelectedValue : 0,
                EditorId = cboEditor.SelectedValue is int ? (int)cboEditor.SelectedValue : 0,
                SocialMediaManagerId = cboSocial.SelectedValue is int ? (int)cboSocial.SelectedValue : 0
            };

            if (_existing == null)
            {
                var added = await _client.CreateAsync(x);
                return added.Success ? null : added.Error;
            }

            var updated = await _client.UpdateAsync(x);
            return updated.Success ? null : updated.Error;
        }
    }
}