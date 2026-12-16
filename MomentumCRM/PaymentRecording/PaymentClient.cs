using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MomentumCRM.domain.entities;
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
        public Task<ApiResponse<List<Payment>>> LedgerAsync(int? branchId)
        {
            string url = "api/payments";
            if (branchId.HasValue) url += "?branchId=" + branchId.Value;
            return _api.GetAsync<List<Payment>>(url);
        }

        public Task<ApiResponse<List<Payment>>> RetainerOptionsAsync()
        {
            return _api.GetAsync<List<Payment>>("api/payments/retainers");
        }

        public Task<ApiResponse<int>> RecordAsync(Payment x)
        {
            return _api.PostAsync<int>("api/payments", x);
        }

        // Admin: voids the payment now. The reason is required.
        public Task<ApiResponse<object>> VoidAsync(int id, string reason)
        {
            return _api.PutAsync("api/payments/" + id + "/void", new Payment { VoidReason = reason });
        }

        // Manager: asks the Admin to void it. Nothing changes until the Admin approves.
        public Task<ApiResponse<object>> RequestVoidAsync(int id, string reason)
        {
            return _api.PutAsync("api/payments/" + id + "/void-request", new Payment { VoidReason = reason });
        }

        // Admin: approve or reject a Manager's request
        public Task<ApiResponse<object>> ApproveVoidAsync(int id)
        {
            return _api.PutAsync("api/payments/" + id + "/void-request/approve", new object());
        }

        public Task<ApiResponse<object>> RejectVoidAsync(int id, string reason)
        {
            return _api.PutAsync("api/payments/" + id + "/void-request/reject", new Payment { VoidReason = reason });
        }

        // Admin or Manager: emails the customer a reminder for an overdue month (or the "work paused" notice when the retainer is paused for lateness)
        public Task<ApiResponse<object>> RemindAsync(int retainerId, DateTime forMonth)
        {
            return _api.PutAsync("api/payments/remind", new Payment { RetainerId = retainerId, ForMonth = forMonth });
        }

        // The emails sent about one retainer's month, newest first
        public Task<ApiResponse<List<PaymentReminder>>> RemindersAsync(int retainerId, DateTime forMonth)
        {
            return _api.GetAsync<List<PaymentReminder>>("api/payments/reminders?retainerId=" + retainerId + "&forMonth=" + forMonth.ToString("yyyy-MM-dd"));
        }
    }
}