using System;
using System.Threading.Tasks;
using MomentumCRM.Models;

namespace MomentumCRM.Services
{
    public class ReportClient
    {
        private readonly ApiClient _api;

        public ReportClient(ApiClient api)
        {
            _api = api;
        }

        // kind: payments, interactions, production, contracts or requests
        public Task<ApiResponse<ReportDto>> GetAsync(string kind, DateTime from, DateTime to, int? branchId)
        {
            string url = "api/reports/" + kind + "?from=" + from.ToString("yyyy-MM-dd") + "&to=" + to.ToString("yyyy-MM-dd");
            if (branchId.HasValue) url += "&branchId=" + branchId.Value;
            return _api.GetAsync<ReportDto>(url);
        }
    }
}