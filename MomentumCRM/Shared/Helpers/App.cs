using MomentumCRM.Models;
using MomentumCRM.Services;
using System.Windows.Forms;

namespace MomentumCRM.Helpers
{
    // Holds what every form needs: the API client, the login calls, the logged-in user and the chosen branch
    public static class App
    {
        public static ApiClient Api { get; set; }
        public static AuthClient Auth { get; set; }
        public static UserSession Session { get; set; }

        // The branch picked in the top bar. null = all branches.
        public static int? BranchId { get; set; }
    }
}