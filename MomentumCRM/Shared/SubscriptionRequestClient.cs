using System.Collections.Generic;
using System.Threading.Tasks;
using MomentumCRM.domain.entities;

namespace MomentumCRM.Services
{
    // Plan change and cancellation requests. The agency Admin sends them, the Super Admin decides.
    public class SubscriptionRequestClient
    {
        private readonly ApiClient _api;

        public SubscriptionRequestClient(ApiClient api)
        {
            _api = api;
        }

        // ---- agency Admin ----
        public Task<ApiResponse<List<SubscriptionPlan>>> PlansAsync()
        {
            return _api.GetAsync<List<SubscriptionPlan>>("api/subscription-requests/plans");
        }

        public Task<ApiResponse<List<SubscriptionRequest>>> MineAsync()
        {
            return _api.GetAsync<List<SubscriptionRequest>>("api/subscription-requests/mine");
        }

        public Task<ApiResponse<object>> RequestChangeAsync(int planId, string reason)
        {
            return _api.PostAsync<object>("api/subscription-requests/change",
                new SubscriptionRequest { RequestedPlanId = planId, Reason = reason });
        }

        public Task<ApiResponse<object>> RequestCancellationAsync(string reason)
        {
            return _api.PostAsync<object>("api/subscription-requests/cancel", new SubscriptionRequest { Reason = reason });
        }

        public Task<ApiResponse<object>> WithdrawAsync(int id)
        {
            return _api.PutAsync("api/subscription-requests/" + id + "/withdraw", new object());
        }

        // ---- Super Admin ----
        public Task<ApiResponse<List<SubscriptionRequest>>> ListAsync(bool pendingOnly)
        {
            return _api.GetAsync<List<SubscriptionRequest>>("api/subscription-requests?pendingOnly=" + (pendingOnly ? "true" : "false"));
        }

        public Task<ApiResponse<object>> ApproveAsync(int id, string note)
        {
            return _api.PutAsync("api/subscription-requests/" + id + "/approve", new SubscriptionRequest { DecisionNote = note });
        }

        public Task<ApiResponse<object>> DeclineAsync(int id, string note)
        {
            return _api.PutAsync("api/subscription-requests/" + id + "/decline", new SubscriptionRequest { DecisionNote = note });
        }
    }
}