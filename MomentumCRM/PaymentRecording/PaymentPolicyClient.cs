using System.Collections.Generic;
using System.Threading.Tasks;
using MomentumCRM.Models;

namespace MomentumCRM.Services
{
    // The agency's payment policy and the payments that are late
    public class PaymentPolicyClient
    {
        private readonly ApiClient _api;

        public PaymentPolicyClient(ApiClient api)
        {
            _api = api;
        }

        public Task<ApiResponse<PaymentPolicyDto>> GetAsync()
        {
            return _api.GetAsync<PaymentPolicyDto>("api/payment-policy");
        }

        public Task<ApiResponse<object>> SaveAsync(PaymentPolicyDto x)
        {
            return _api.PutAsync("api/payment-policy", x);
        }

        public Task<ApiResponse<List<OverdueDto>>> OverdueAsync(int? branchId)
        {
            return _api.GetAsync<List<OverdueDto>>("api/payment-policy/overdue" + (branchId.HasValue ? "?branchId=" + branchId.Value : ""));
        }
    }
}
