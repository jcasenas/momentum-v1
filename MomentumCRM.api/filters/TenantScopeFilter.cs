using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MomentumCRM.api.filters
{
    // The Super Admin has no agency database, so every agency endpoint (customers, payments, users...) answers 403.
    // Only these controllers are for the platform.
    public class TenantScopeFilter : IActionFilter
    {
        private static readonly HashSet<string> PlatformControllers =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Auth", "Terms", "Subscription", "Agencies", "Plans", "Subscriptions", "SubscriptionRequests", "Account", "Sync" };

        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.HttpContext.User.FindFirst("userrole")?.Value != "SuperAdmin") return;

            string controller = context.RouteData.Values["controller"]?.ToString() ?? "";
            if (!PlatformControllers.Contains(controller))
                context.Result = new ForbidResult();
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}