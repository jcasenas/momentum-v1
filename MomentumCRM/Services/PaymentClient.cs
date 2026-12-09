using System.Collections.Generic;
using System.Threading.Tasks;
using MomentumCRM.Models;

namespace MomentumCRM.Services
{
    public class PaymentClient
    {
        private readonly ApiClient _api;

        public PaymentClient(ApiClient api)
        {
            _api = api;
        }

        // branchId null = all branches (the API holds Managers to their own branch anyway)
        public Task<ApiResponse<PaymentLedgerDto>> LedgerAsync(int? branchId)
        {
            string url = "api/payments";
            if (branchId.HasValue) url += "?branchId=" + branchId.Value;
            return _api.GetAsync<PaymentLedgerDto>(url);
        }

        public Task<ApiResponse<List<RetainerOptionDto>>> RetainerOptionsAsync()
        {
            return _api.GetAsync<List<RetainerOptionDto>>("api/payments/retainers");
        }

        public Task<ApiResponse<int>> RecordAsync(PaymentDto x)
        {
            return _api.PostAsync<int>("api/payments", x);
        }

        // Admin: voids the payment now. The reason is required.
        public Task<ApiResponse<object>> VoidAsync(int id, string reason)
        {
            return _api.PutAsync("api/payments/" + id + "/void", new VoidReasonDto { Reason = reason });
        }

        // Manager: asks the Admin to void it. Nothing changes until the Admin approves.
        public Task<ApiResponse<object>> RequestVoidAsync(int id, string reason)
        {
            return _api.PutAsync("api/payments/" + id + "/void-request", new VoidReasonDto { Reason = reason });
        }

        // Admin: approve or reject a Manager's request
        public Task<ApiResponse<object>> ApproveVoidAsync(int id)
        {
            return _api.PutAsync("api/payments/" + id + "/void-request/approve", new object());
        }

        public Task<ApiResponse<object>> RejectVoidAsync(int id, string reason)
        {
            return _api.PutAsync("api/payments/" + id + "/void-request/reject", new VoidReasonDto { Reason = reason });
        }
    }
}