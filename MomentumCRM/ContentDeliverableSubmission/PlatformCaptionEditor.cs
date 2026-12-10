using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MomentumCRM.domain.entities;
using MomentumCRM.Models;

namespace MomentumCRM.Forms
{
    // The caption and posting date and time for each platform of a deliverable.
    // "Same caption" and "Same posting date and time" are ticked by default, so one caption and one time cover every platform.
    // Untick either to write them for each platform on its own.
    public class PlatformCaptionEditor : FlowLayoutPanel
    {
        private const string TimeFormat = "MMM d, yyyy  h:mm tt";

        private readonly List<string> _platforms;
        private readonly CheckBox chkSameCaption = new CheckBox { Text = "Same caption for every platform", AutoSize = true, Checked = true };
        private readonly CheckBox chkSameTime = new CheckBox { Text = "Same posting date and time for every platform", AutoSize = true, Checked = true };

        private readonly Label lblSharedCaption = new Label { Text = "Caption", AutoSize = true, Margin = new Padding(0, 8, 0, 2) };
        private readonly TextBox txtSharedCaption = new TextBox { MaxLength = 1000, Multiline = true, Width = 384, Height = 90 };
        private readonly Label lblSharedTime = new Label { Text = "Posts on", AutoSize = true, Margin = new Padding(0, 8, 0, 2) };
        private readonly DateTimePicker dtpSharedTime = NewPicker();

        private readonly Dictionary<string, Label> _captionLabels = new Dictionary<string, Label>();
        private readonly Dictionary<string, TextBox> _captions = new Dictionary<string, TextBox>();
        private readonly Dictionary<string, Label> _timeLabels = new Dictionary<string, Label>();
        private readonly Dictionary<string, DateTimePicker> _times = new Dictionary<string, DateTimePicker>();

        public PlatformCaptionEditor(List<DeliverablePlatform> platforms)
        {
            _platforms = platforms.Select(p => p.Platform.ToString()).ToList();

            FlowDirection = FlowDirection.TopDown;
            WrapContents = false;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Width = 384;
            Margin = new Padding(0);

            foreach (var p in platforms)
            {
                _captionLabels[p.Platform.ToString()] = new Label { Text = "Caption for " + p.Platform, AutoSize = true, Margin = new Padding(0, 8, 0, 2) };
                _captions[p.Platform.ToString()] = new TextBox { MaxLength = 1000, Multiline = true, Width = 384, Height = 70 };
                _timeLabels[p.Platform.ToString()] = new Label { Text = p.Platform + " posts on", AutoSize = true, Margin = new Padding(0, 8, 0, 2) };
                _times[p.Platform.ToString()] = NewPicker();
            }

            if (_platforms.Count > 1)
            {
                Controls.Add(chkSameCaption);
                Controls.Add(chkSameTime);
            }

            // the shared boxes first, then one block per platform; Refresh decides which are shown
            Controls.Add(lblSharedCaption);
            Controls.Add(txtSharedCaption);
            Controls.Add(lblSharedTime);
            Controls.Add(dtpSharedTime);
            foreach (string name in _platforms)
            {
                Controls.Add(_captionLabels[name]);
                Controls.Add(_captions[name]);
                Controls.Add(_timeLabels[name]);
                Controls.Add(_times[name]);
            }

            Prefill(platforms);

            chkSameCaption.CheckedChanged += (s, e) => RefreshVisible();
            chkSameTime.CheckedChanged += (s, e) => RefreshVisible();
            RefreshVisible();
        }

        private static DateTimePicker NewPicker()
        {
            return new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = TimeFormat,
                Width = 240,
                MinDate = DateTime.Today,
                Value = DateTime.Today.AddDays(1).AddHours(9)
            };
        }

        // When the deliverable already has captions (it was sent back), start from them
        private void Prefill(List<DeliverablePlatform> platforms)
        {
            var written = platforms.Where(p => !string.IsNullOrWhiteSpace(p.Caption)).ToList();
            if (written.Count == 0) return;

            foreach (var p in platforms)
            {
                _captions[p.Platform.ToString()].Text = p.Caption ?? "";
                if (p.PostAt.HasValue) _times[p.Platform.ToString()].Value = Clamp(p.PostAt.Value);
            }

            var first = platforms[0];
            txtSharedCaption.Text = first.Caption ?? "";
            if (first.PostAt.HasValue) dtpSharedTime.Value = Clamp(first.PostAt.Value);

            chkSameCaption.Checked = platforms.All(p => p.Caption == first.Caption);
            chkSameTime.Checked = platforms.All(p => p.PostAt == first.PostAt);
        }

        // A time in the past can't be picked (MinDate is today)
        private static DateTime Clamp(DateTime value)
        {
            return value.Date < DateTime.Today ? DateTime.Today.AddDays(1).AddHours(9) : value;
        }

        private void RefreshVisible()
        {
            bool single = _platforms.Count == 1;
            bool sameCaption = single || chkSameCaption.Checked;
            bool sameTime = single || chkSameTime.Checked;

            lblSharedCaption.Visible = txtSharedCaption.Visible = sameCaption;
            lblSharedTime.Visible = dtpSharedTime.Visible = sameTime;
            lblSharedCaption.Text = single ? "Caption for " + _platforms[0] : "Caption";
            lblSharedTime.Text = single ? _platforms[0] + " posts on" : "Posts on";

            foreach (string name in _platforms)
            {
                _captionLabels[name].Visible = _captions[name].Visible = !sameCaption;
                _timeLabels[name].Visible = _times[name].Visible = !sameTime;
            }
        }

        // One entry per platform, with what was typed (the shared caption and time are copied to each)
        public List<DeliverablePlatform> Entries()
        {
            bool single = _platforms.Count == 1;
            bool sameCaption = single || chkSameCaption.Checked;
            bool sameTime = single || chkSameTime.Checked;

            var list = new List<DeliverablePlatform>();
            foreach (string name in _platforms)
            {
                string caption = sameCaption ? txtSharedCaption.Text : _captions[name].Text;
                DateTime at = sameTime ? dtpSharedTime.Value : _times[name].Value;
                list.Add(new DeliverablePlatform
                {
                    Platform = (MomentumCRM.domain.enums.Platform)Enum.Parse(typeof(MomentumCRM.domain.enums.Platform), name),
                    Caption = string.IsNullOrWhiteSpace(caption) ? null : caption.Trim(),
                    PostAt = at
                });
            }
            return list;
        }
    }
}