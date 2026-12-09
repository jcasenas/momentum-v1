using System.Threading.Tasks;
using MomentumCRM.Models;

namespace MomentumCRM.Services
{
    public class DashboardClient
    {
        private readonly ApiClient _api;

        public DashboardClient(ApiClient api)
        {
            _api = api;
        }

        // weeks: how far back the output and platform charts go. branchId null = all branches.
        public Task<ApiResponse<DashboardDto>> GetAsync(int weeks, int? branchId)
        {
            string url = "api/dashboard?weeks=" + weeks;
            if (branchId.HasValue) url += "&branchId=" + branchId.Value;
            return _api.GetAsync<DashboardDto>(url);
        }
    }
}