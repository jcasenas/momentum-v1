using System.Collections.Generic;
using System.Threading.Tasks;
using MomentumCRM.Models;

namespace MomentumCRM.Services
{
    public class CustomerClient
    {
        private readonly ApiClient _api;

        public CustomerClient(ApiClient api)
        {
            _api = api;
        }

        // branchId null = all branches (the API holds Managers to their own branch anyway)
        // archived true = archived customers only
        public Task<ApiResponse<List<CustomerDto>>> ListAsync(int? branchId, bool archived = false)
        {
            string url = "api/customers?archived=" + (archived ? "true" : "false");
            if (branchId.HasValue) url += "&branchId=" + branchId.Value;
            return _api.GetAsync<List<CustomerDto>>(url);
        }

        // Customers for a dropdown on another screen. Retainers and contracts leave Prospects out.
        public Task<ApiResponse<List<CustomerOption>>> OptionsAsync(bool includeProspects)
        {
            return _api.GetAsync<List<CustomerOption>>("api/customers/options?includeProspects=" + (includeProspects ? "true" : "false"));
        }

        public Task<ApiResponse<List<ManagerDto>>> ManagersAsync()
        {
            return _api.GetAsync<List<ManagerDto>>("api/customers/managers");
        }

        public Task<ApiResponse<int>> AddAsync(CustomerDto x)
        {
            return _api.PostAsync<int>("api/customers", x);
        }

        public Task<ApiResponse<object>> UpdateAsync(CustomerDto x)
        {
            return _api.PutAsync("api/customers/" + x.CustomerId, x);
        }

        // archive true = archive, false = restore
        public Task<ApiResponse<object>> ArchiveAsync(int id, bool archive)
        {
            return _api.PutAsync("api/customers/" + id + "/archive?archived=" + (archive ? "true" : "false"), new object());
        }
    }
}