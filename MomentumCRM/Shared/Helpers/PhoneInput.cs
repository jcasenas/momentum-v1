using System;
using System.Windows.Forms;

namespace MomentumCRM.Helpers
{
    // Turns a TextBox into a mobile-number box for the agency's country:
    //  - the country code is always shown and cannot be erased ("+63 ")
    //  - only digits can be typed; pasted text has everything else removed
    //  - the number is grouped while typing ("+63 932 342 1028"), 0932... / 932... / +63 932... all end up the same
    public static class PhoneInput
    {
        public static void Attach(TextBox box, string countryCode)
        {
            PhoneFormat f = PhoneFormats.For(countryCode);
            bool busy = false;

            box.MaxLength = 30;

            box.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && (e.KeyChar < '0' || e.KeyChar > '9'))
                    e.Handled = true;
            };

            box.TextChanged += (s, e) =>
            {
                if (busy) return;
                busy = true;
                try
                {
                    string text = box.Text;
                    int caret = box.SelectionStart;

                    // typed digits left of the caret, not counting the fixed country code
                    int digitsLeft = 0;
                    for (int i = 0; i < caret && i < text.Length; i++)
                        if (text[i] >= '0' && text[i] <= '9') digitsLeft++;
                    if (text.TrimStart().StartsWith("+")) digitsLeft -= f.DialCode.Length;
                    if (digitsLeft < 0) digitsLeft = 0;

                    string national = PhoneFormats.NationalDigits(f, text);
                    string shown = national.Length == 0 ? f.Prefix : PhoneFormats.Format(f, national);
                    if (digitsLeft > national.Length) digitsLeft = national.Length;

                    int newCaret = f.Prefix.Length;
                    int seen = 0;
                    while (newCaret < shown.Length && seen < digitsLeft)
                    {
                        if (shown[newCaret] >= '0' && shown[newCaret] <= '9') seen++;
                        newCaret++;
                    }

                    if (shown != text) box.Text = shown;
                    box.SelectionStart = Math.Min(newCaret, box.Text.Length);
                    box.SelectionLength = 0;
                }
                finally
                {
                    busy = false;
                }
            };

            // keep the caret out of the country code
            Action keepAfterPrefix = () =>
            {
                if (box.SelectionLength == 0 && box.SelectionStart < f.Prefix.Length)
                    box.SelectionStart = Math.Min(f.Prefix.Length, box.Text.Length);
            };
            box.Enter += (s, e) => keepAfterPrefix();
            box.MouseUp += (s, e) => keepAfterPrefix();
            box.KeyUp += (s, e) => keepAfterPrefix();

            if (string.IsNullOrEmpty(box.Text)) box.Text = f.Prefix;
        }

        // Fills the box with a saved number (or just the country code when there is none)
        public static void Show(TextBox box, string saved, string countryCode)
        {
            box.Text = string.IsNullOrWhiteSpace(saved) ? PhoneFormats.For(countryCode).Prefix : saved;
        }

        // Reads the box. value is the formatted number, or null when it was left empty (and is not required).
        public static bool Read(TextBox box, string countryCode, bool required, out string value, out string error)
        {
            value = null;
            error = null;

            PhoneFormat f = PhoneFormats.For(countryCode);
            if (PhoneFormats.NationalDigits(f, box.Text).Length == 0)
            {
                if (required)
                {
                    error = "Enter a mobile number, like " + f.Example + ".";
                    return false;
                }
                return true;
            }

            string formatted;
            if (!PhoneFormats.TryNormalize(countryCode, box.Text, out formatted, out error))
                return false;

            value = formatted;
            return true;
        }
    }
}