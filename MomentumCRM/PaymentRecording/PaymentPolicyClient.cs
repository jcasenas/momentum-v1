using System.Collections.Generic;
using System.Threading.Tasks;
using MomentumCRM.domain.entities;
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

        public Task<ApiResponse<PaymentPolicy>> GetAsync()
        {
            return _api.GetAsync<PaymentPolicy>("api/payment-policy");
        }

        public Task<ApiResponse<object>> SaveAsync(PaymentPolicy x)
        {
            return _api.PutAsync("api/payment-policy", x);
        }

        public Task<ApiResponse<List<Payment>>> OverdueAsync(int? branchId)
        {
            return _api.GetAsync<List<Payment>>("api/payment-policy/overdue" + (branchId.HasValue ? "?branchId=" + branchId.Value : ""));
        }
    }
}