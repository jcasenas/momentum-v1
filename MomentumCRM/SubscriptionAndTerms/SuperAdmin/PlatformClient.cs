using System.Collections.Generic;
using System.Threading.Tasks;
using MomentumCRM.domain.entities;

namespace MomentumCRM.Services
{
    // Super Admin only: subscription plans, every agency's subscription, and the terms and conditions
    public class PlatformClient
    {
        private readonly ApiClient _api;

        public PlatformClient(ApiClient api)
        {
            _api = api;
        }

        // archived true = archived plans only
        public Task<ApiResponse<List<SubscriptionPlan>>> PlansAsync(bool archived = false)
        {
            return _api.GetAsync<List<SubscriptionPlan>>("api/plans?archived=" + (archived ? "true" : "false"));
        }

        public Task<ApiResponse<int>> AddPlanAsync(SubscriptionPlan x)
        {
            return _api.PostAsync<int>("api/plans", x);
        }

        public Task<ApiResponse<object>> UpdatePlanAsync(SubscriptionPlan x)
        {
            return _api.PutAsync("api/plans/" + x.SubscriptionPlanId, x);
        }

        // archive true = archive, false = restore
        public Task<ApiResponse<object>> ArchivePlanAsync(int id, bool archive)
        {
            return _api.PutAsync("api/plans/" + id + "/archive?archived=" + (archive ? "true" : "false"), new object());
        }

        // ---------- subscriptions of every agency ----------
        public Task<ApiResponse<List<CompanySubscription>>> SubscriptionsAsync()
        {
            return _api.GetAsync<List<CompanySubscription>>("api/subscriptions");
        }

        // Another year, from the later of today and the current end date
        public Task<ApiResponse<object>> RenewAsync(int subscriptionId)
        {
            return _api.PostAsync<object>("api/subscriptions/" + subscriptionId + "/renew", new object());
        }

        public Task<ApiResponse<object>> ChangePlanAsync(int subscriptionId, int planId)
        {
            return _api.PutAsync("api/subscriptions/" + subscriptionId + "/plan", new CompanySubscription { SubscriptionPlanId = planId });
        }

        public Task<ApiResponse<object>> CancelSubscriptionAsync(int subscriptionId)
        {
            return _api.PostAsync<object>("api/subscriptions/" + subscriptionId + "/cancel", new object());
        }

        public Task<ApiResponse<List<TermsVersion>>> TermsVersionsAsync()
        {
            return _api.GetAsync<List<TermsVersion>>("api/terms/versions");
        }

        public Task<ApiResponse<int>> PublishTermsAsync(string title, string body)
        {
            return _api.PostAsync<int>("api/terms/versions", new TermsVersion { Title = title, Body = body });
        }
    }
}