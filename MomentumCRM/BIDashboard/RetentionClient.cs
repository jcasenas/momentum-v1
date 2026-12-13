using System.Collections.Generic;
using System.Threading.Tasks;
using MomentumCRM.domain.entities;
using MomentumCRM.Models;

namespace MomentumCRM.Services
{
    public class RetentionClient
    {
        private readonly ApiClient _api;

        public RetentionClient(ApiClient api)
        {
            _api = api;
        }

        // Active retainers (with customer, tier and current promotion names)
        public Task<ApiResponse<List<Retainer>>> RetainersAsync(int? branchId)
        {
            string url = "api/retention/retainers";
            if (branchId.HasValue) url += "?branchId=" + branchId.Value;
            return _api.GetAsync<List<Retainer>>(url);
        }

        // Takes back a promotion that Open Retention offered
        // The reason is required and saved in the history
        public Task<ApiResponse<object>> RemoveAsync(int retainerId, string reason)
        {
            return _api.PutAsync("api/retention/remove/" + retainerId, new RetentionAction { Reason = reason });
        }

        // The customer actions history, newest first (a Manager gets only their own customers)
        public Task<ApiResponse<List<RetentionAction>>> HistoryAsync(int? branchId)
        {
            string url = "api/retention/history";
            if (branchId.HasValue) url += "?branchId=" + branchId.Value;
            return _api.GetAsync<List<RetentionAction>>(url);
        }

        // Emails the customer about the promotion their retainer now has (the customer's email on record, sent through Brevo)
        public Task<ApiResponse<object>> EmailAsync(int retainerId)
        {
            return _api.PutAsync("api/retention/email/" + retainerId, new object());
        }

        // Sends RetainerId, PromotionId and PromotionReason (the Business Intelligence basis)
        public Task<ApiResponse<object>> OfferAsync(Retainer x)
        {
            return _api.PutAsync("api/retention/offer", x);
        }
    }
}