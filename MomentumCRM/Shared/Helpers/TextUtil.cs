using System;
using System.Text;

namespace MomentumCRM.Helpers
{
    public static class TextUtil
    {
        // "SocialMediaManager" -> "Social Media Manager", "InProgress" -> "In Progress"
        public static string Humanize(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";

            var sb = new StringBuilder();
            for (int i = 0; i < value.Length; i++)
            {
                if (i > 0 && char.IsUpper(value[i])) sb.Append(' ');
                sb.Append(value[i]);
            }
            return sb.ToString();
        }

        // A UTC time as "just now", "5 min ago", "3 hours ago", "yesterday", "4 days ago"
        public static string Ago(DateTime utc)
        {
            TimeSpan span = DateTime.UtcNow - DateTime.SpecifyKind(utc, DateTimeKind.Utc);
            if (span.TotalMinutes < 1) return "just now";
            if (span.TotalHours < 1) return (int)span.TotalMinutes + " min ago";
            if (span.TotalDays < 1) return (int)span.TotalHours + (span.TotalHours < 2 ? " hour ago" : " hours ago");
            if (span.TotalDays < 2) return "yesterday";
            return (int)span.TotalDays + " days ago";
        }

        // "Social Media Manager" -> "SocialMediaManager"
        public static string Dehumanize(string value)
        {
            return string.IsNullOrEmpty(value) ? "" : value.Replace(" ", "");
        }
    }
}