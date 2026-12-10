using System.Collections.Generic;
using System.Threading.Tasks;
using MomentumCRM.domain.entities;
using MomentumCRM.Models;

namespace MomentumCRM.Services
{
    // The Admin's notices about overdue payments
    public class NotificationClient
    {
        private readonly ApiClient _api;

        public NotificationClient(ApiClient api)
        {
            _api = api;
        }

        public Task<ApiResponse<List<Notification>>> ListAsync(bool openOnly, int? branchId)
        {
            return _api.GetAsync<List<Notification>>("api/notifications?openOnly=" + (openOnly ? "true" : "false")
                                                    + (branchId.HasValue ? "&branchId=" + branchId.Value : ""));
        }

        public Task<ApiResponse<int>> UnreadCountAsync()
        {
            return _api.GetAsync<int>("api/notifications/unread-count");
        }

        public Task<ApiResponse<object>> MarkAllReadAsync()
        {
            return _api.PutAsync("api/notifications/read-all", new object());
        }

        public Task<ApiResponse<object>> ApproveAsync(int id)
        {
            return _api.PutAsync("api/notifications/" + id + "/approve", new object());
        }

        public Task<ApiResponse<object>> DismissAsync(int id)
        {
            return _api.PutAsync("api/notifications/" + id + "/dismiss", new object());
        }

        // Looks for late payments now. Returns how many new notices were raised.
        public Task<ApiResponse<int>> CheckNowAsync()
        {
            return _api.PostAsync<int>("api/notifications/check", new object());
        }
    }
}