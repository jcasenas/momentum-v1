#nullable disable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MomentumCRM.domain.rules
{
    // One row per supported country. To add a country, add one line to PhoneFormats.All.
    public sealed class PhoneFormat
    {
        public string Code { get; }              // ISO 3166 alpha-2, stored on the agency ("PH")
        public string Name { get; }
        public string DialCode { get; }          // without the plus ("63")
        public string Trunk { get; }             // prefix people dial at home but is not part of the number ("0"); "" if none
        public int MinDigits { get; }            // digits after the country code and trunk
        public int MaxDigits { get; }
        public string[] Starts { get; }          // allowed first digit(s) of the national number (mobile ranges)
        public int[] Groups { get; }             // group sizes; whatever is left becomes the last group
        public string Example { get; }

        public PhoneFormat(string code, string name, string dial, string trunk, int min, int max, string[] starts, int[] groups, string example)
        {
            Code = code; Name = name; DialCode = dial; Trunk = trunk;
            MinDigits = min; MaxDigits = max; Starts = starts; Groups = groups; Example = example;
        }

        public string Prefix { get { return "+" + DialCode + " "; } }

        public override string ToString() { return Name; }
    }

    public static class PhoneFormats
    {
        public static readonly PhoneFormat[] All =
        {
            new PhoneFormat("PH", "Philippines",   "63", "0", 10, 10, new[] { "9" },                 new[] { 3, 3 }, "+63 932 342 1028"),
            new PhoneFormat("SG", "Singapore",     "65", "",   8,  8, new[] { "8", "9" },            new[] { 4 },    "+65 9123 4567"),
            new PhoneFormat("MY", "Malaysia",      "60", "0",  9, 10, new[] { "1" },                 new[] { 2, 3 }, "+60 12 345 6789"),
            new PhoneFormat("ID", "Indonesia",     "62", "0",  9, 12, new[] { "8" },                 new[] { 3, 4 }, "+62 812 3456 7890"),
            new PhoneFormat("TH", "Thailand",      "66", "0",  9,  9, new[] { "6", "8", "9" },       new[] { 2, 3 }, "+66 81 234 5678"),
            new PhoneFormat("VN", "Vietnam",       "84", "0",  9,  9, new[] { "3", "5", "7", "8", "9" }, new[] { 2, 3 }, "+84 91 234 5678"),
            new PhoneFormat("JP", "Japan",         "81", "0", 10, 10, new[] { "7", "8", "9" },       new[] { 2, 4 }, "+81 90 1234 5678"),
            new PhoneFormat("IN", "India",         "91", "0", 10, 10, new[] { "6", "7", "8", "9" },  new[] { 5 },    "+91 98765 43210"),
            new PhoneFormat("AU", "Australia",     "61", "0",  9,  9, new[] { "4" },                 new[] { 3, 3 }, "+61 412 345 678"),
            new PhoneFormat("GB", "United Kingdom","44", "0", 10, 10, new[] { "7" },                 new[] { 4 },    "+44 7912 345678"),
            new PhoneFormat("US", "United States", "1",  "1", 10, 10, new[] { "2", "3", "4", "5", "6", "7", "8", "9" }, new[] { 3, 3 }, "+1 415 555 2671"),
            new PhoneFormat("CA", "Canada",        "1",  "1", 10, 10, new[] { "2", "3", "4", "5", "6", "7", "8", "9" }, new[] { 3, 3 }, "+1 604 555 0199"),
        };

        public const string DefaultCode = "PH";

        public static PhoneFormat For(string code)
        {
            if (!string.IsNullOrWhiteSpace(code))
            {
                PhoneFormat f = All.FirstOrDefault(x => string.Equals(x.Code, code.Trim(), StringComparison.OrdinalIgnoreCase));
                if (f != null) return f;
            }
            return All.First(x => x.Code == DefaultCode);
        }

        public static bool IsKnown(string code)
        {
            return !string.IsNullOrWhiteSpace(code) &&
                   All.Any(x => string.Equals(x.Code, code.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        // ---- the number part (digits after the country code), as far as it can be told while typing ----
        // Accepts "+63 932 342 1028", "0932 342 1028", "932 342 1028", "63 932 ...", "0063 932 ...". Letters are ignored.
        public static string NationalDigits(PhoneFormat f, string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";

            string t = raw.Trim();
            bool international = t.StartsWith("+") || t.StartsWith("00");

            var sb = new StringBuilder();
            foreach (char c in t)
                if (c >= '0' && c <= '9') sb.Append(c);
            string d = sb.ToString();

            if (t.StartsWith("00") && !t.StartsWith("+")) d = d.Substring(2);

            if (international)
            {
                if (d.StartsWith(f.DialCode)) d = d.Substring(f.DialCode.Length);
            }
            else if (d.StartsWith(f.DialCode) && d.Length > f.MaxDigits + f.Trunk.Length)
            {
                d = d.Substring(f.DialCode.Length);
            }

            // the dialled-at-home prefix is never part of the number (national numbers here never start with it)
            if (f.Trunk.Length > 0 && d.StartsWith(f.Trunk)) d = d.Substring(f.Trunk.Length);

            if (d.Length > f.MaxDigits) d = d.Substring(0, f.MaxDigits);
            return d;
        }

        // "9323421028" -> "+63 932 342 1028" (also works on a half-typed number: "+63 932 3")
        public static string Format(PhoneFormat f, string nationalDigits)
        {
            var sb = new StringBuilder(f.Prefix);
            int pos = 0;
            foreach (int size in f.Groups)
            {
                if (pos >= nationalDigits.Length) return sb.ToString().TrimEnd();
                int take = Math.Min(size, nationalDigits.Length - pos);
                sb.Append(nationalDigits, pos, take).Append(' ');
                pos += take;
            }
            if (pos < nationalDigits.Length) sb.Append(nationalDigits.Substring(pos));
            return sb.ToString().TrimEnd();
        }

        // ---- strict check used when saving (screens and API) ----
        // Empty is fine here: the caller decides whether the field is required. formatted is "" for empty.
        public static bool TryNormalize(string countryCode, string raw, out string formatted, out string error)
        {
            formatted = "";
            error = null;

            if (string.IsNullOrWhiteSpace(raw)) return true;

            PhoneFormat f = For(countryCode);

            foreach (char c in raw)
            {
                bool ok = (c >= '0' && c <= '9') || c == ' ' || c == '-' || c == '(' || c == ')' || c == '.' || c == '+';
                if (!ok)
                {
                    error = "The mobile number can only contain digits.";
                    return false;
                }
            }

            string t = raw.Trim();
            if ((t.StartsWith("+") || t.StartsWith("00")))
            {
                string digits = new string(t.Where(ch => ch >= '0' && ch <= '9').ToArray());
                if (t.StartsWith("00") && !t.StartsWith("+")) digits = digits.Substring(2);
                if (!digits.StartsWith(f.DialCode))
                {
                    error = "This agency is in " + f.Name + ", so numbers must start with +" + f.DialCode + ".";
                    return false;
                }
            }

            string national = NationalDigits(f, raw);

            if (national.Length < f.MinDigits || national.Length > f.MaxDigits || !f.Starts.Any(s => national.StartsWith(s)))
            {
                error = "Enter a valid " + f.Name + " mobile number, like " + f.Example + ".";
                return false;
            }

            // NationalDigits cuts extra digits; refuse them instead of silently changing what was typed
            int typed = new string(raw.Where(ch => ch >= '0' && ch <= '9').ToArray()).Length;
            if (t.StartsWith("00") && !t.StartsWith("+")) typed -= 2;
            if (typed > f.DialCode.Length + f.Trunk.Length + f.MaxDigits)
            {
                error = "That number is too long for " + f.Name + ". Example: " + f.Example + ".";
                return false;
            }

            formatted = Format(f, national);
            return true;
        }
    }

    public static class ContactRules
    {
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            string e = email.Trim();
            if (e.Length > 150 || e.Contains(" ")) return false;

            int at = e.IndexOf('@');
            if (at <= 0 || at != e.LastIndexOf('@') || at == e.Length - 1) return false;

            string domain = e.Substring(at + 1);
            int dot = domain.LastIndexOf('.');
            return dot > 0 && dot < domain.Length - 2 && !domain.StartsWith(".") && !domain.EndsWith(".") && !domain.Contains("..");
        }
    }
}