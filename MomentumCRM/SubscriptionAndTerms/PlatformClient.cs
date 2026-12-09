using System.Collections.Generic;
using System.Threading.Tasks;
using MomentumCRM.Models;

namespace MomentumCRM.Services
{
    // Super Admin only: subscription plans and the terms and conditions
    public class PlatformClient
    {
        private readonly ApiClient _api;

        public PlatformClient(ApiClient api)
        {
            _api = api;
        }

        // archived true = archived plans only
        public Task<ApiResponse<List<PlanDto>>> PlansAsync(bool archived = false)
        {
            return _api.GetAsync<List<PlanDto>>("api/plans?archived=" + (archived ? "true" : "false"));
        }

        public Task<ApiResponse<int>> AddPlanAsync(PlanDto x)
        {
            return _api.PostAsync<int>("api/plans", x);
        }

        public Task<ApiResponse<object>> UpdatePlanAsync(PlanDto x)
        {
            return _api.PutAsync("api/plans/" + x.Id, x);
        }

        // archive true = archive, false = restore
        public Task<ApiResponse<object>> ArchivePlanAsync(int id, bool archive)
        {
            return _api.PutAsync("api/plans/" + id + "/archive?archived=" + (archive ? "true" : "false"), new object());
        }

        // ---------- subscriptions of every agency ----------
        public Task<ApiResponse<List<PlatformSubscriptionDto>>> SubscriptionsAsync()
        {
            return _api.GetAsync<List<PlatformSubscriptionDto>>("api/subscriptions");
        }

        // Another year, from the later of today and the current end date
        public Task<ApiResponse<object>> RenewAsync(int subscriptionId)
        {
            return _api.PostAsync<object>("api/subscriptions/" + subscriptionId + "/renew", new object());
        }

        public Task<ApiResponse<object>> ChangePlanAsync(int subscriptionId, int planId)
        {
            return _api.PutAsync("api/subscriptions/" + subscriptionId + "/plan", new { PlanId = planId });
        }

        public Task<ApiResponse<object>> CancelSubscriptionAsync(int subscriptionId)
        {
            return _api.PostAsync<object>("api/subscriptions/" + subscriptionId + "/cancel", new object());
        }

        public Task<ApiResponse<List<TermsVersionDto>>> TermsVersionsAsync()
        {
            return _api.GetAsync<List<TermsVersionDto>>("api/terms/versions");
        }

        public Task<ApiResponse<int>> PublishTermsAsync(string title, string body)
        {
            return _api.PostAsync<int>("api/terms/versions", new { Title = title, Body = body });
        }
    }
}