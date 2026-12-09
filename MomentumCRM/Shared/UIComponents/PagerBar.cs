using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MomentumCRM.UIComponents
{
    // Prev / Next page controls, docked at the right of a screen's footer label. 10 records per page.
    //
    //     _pager = new PagerBar();
    //     lblFooter.Controls.Add(_pager);
    //     _pager.PageChanged += (s, e) => ApplyFilter();
    //
    //     // in ApplyFilter, after filtering:
    //     _shown = _pager.Slice(filtered);
    //     lblFooter.Text = _pager.Summary("records");
    //
    //     // when search, status or tab changes:
    //     _pager.Reset();
    public class PagerBar : Panel
    {
        public const int PageSize = 10;

        private static readonly Color Ink = ColorTranslator.FromHtml("#68759C");

        private readonly Button _prev = new Button();
        private readonly Button _next = new Button();
        private readonly Label _label = new Label();
        private int _page;     // 0-based
        private int _total;

        public event EventHandler PageChanged;

        public PagerBar()
        {
            Dock = DockStyle.Right;
            Width = 300;
            BackColor = Color.White;
            Padding = new Padding(0, 7, 12, 7);

            _label.Dock = DockStyle.Fill;
            _label.TextAlign = ContentAlignment.MiddleCenter;
            _label.ForeColor = Ink;
            _label.Font = new Font("Segoe UI", 9f);
            _label.UseMnemonic = false;

            Style(_prev, "‹ Prev", DockStyle.Left);
            Style(_next, "Next ›", DockStyle.Right);

            Controls.Add(_label);
            Controls.Add(_prev);
            Controls.Add(_next);

            _prev.Click += (s, e) => Go(-1);
            _next.Click += (s, e) => Go(1);
        }

        private static void Style(Button b, string text, DockStyle dock)
        {
            b.Text = text;
            b.Dock = dock;
            b.Width = 80;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderColor = Ink;
            b.FlatAppearance.BorderSize = 1;
            b.BackColor = Color.White;
            b.ForeColor = Ink;
            b.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
        }

        private void Go(int step)
        {
            int target = _page + step;
            if (target < 0 || target >= Pages) return;
            _page = target;
            var handler = PageChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        private int Pages { get { return Math.Max(1, (_total + PageSize - 1) / PageSize); } }

        // Back to the first page. Call when the search, filter or tab changes.
        public void Reset() { _page = 0; }

        // Returns the rows of the current page (the page is clamped if the list got shorter).
        public List<T> Slice<T>(List<T> items)
        {
            _total = items.Count;
            if (_page >= Pages) _page = Pages - 1;
            if (_page < 0) _page = 0;

            Visible = Pages > 1;
            _label.Text = "Page " + (_page + 1) + " of " + Pages;
            _prev.Enabled = _page > 0;
            _next.Enabled = _page < Pages - 1;

            return items.Skip(_page * PageSize).Take(PageSize).ToList();
        }

        // "Showing 11–20 of 47 records"
        public string Summary(string noun)
        {
            if (_total == 0) return "Showing 0 of 0 " + noun;
            int from = _page * PageSize + 1;
            int to = Math.Min(_total, from + PageSize - 1);
            return "Showing " + from + "–" + to + " of " + _total + " " + noun;
        }
    }
}