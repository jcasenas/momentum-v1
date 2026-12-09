using System;
using System.Configuration;
using System.Windows.Forms;
using MomentumCRM.Forms;
using MomentumCRM.Helpers;
using MomentumCRM.Services;

namespace MomentumCRM
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            // true = text is drawn with GDI+, which is what lets the bundled Outfit font show on labels and buttons
            Application.SetCompatibleTextRenderingDefault(true);

            // ApiBaseUrl is in App.config
            string url = ConfigurationManager.AppSettings["ApiBaseUrl"];
            App.Api = new ApiClient(url);
            App.Auth = new AuthClient(App.Api);

            Application.Run(new LoginForm());
        }
    }
}