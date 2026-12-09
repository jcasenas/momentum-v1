using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace MomentumCRM.Helpers
{
    public static class LinkUtil
    {
        // Opens a web link in the browser. Only http and https links are opened.
        public static void Open(string url)
        {
            Uri uri;
            if (!Uri.TryCreate(url, UriKind.Absolute, out uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                MessageBox.Show("That link can't be opened.", "Open link");
                return;
            }

            Process.Start(uri.AbsoluteUri);
        }
    }
}