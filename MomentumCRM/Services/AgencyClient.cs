using System.Collections.Generic;
using System.Threading.Tasks;
using MomentumCRM.Models;

namespace MomentumCRM.Services
{
    // Super Admin only: agencies and how each one's database is reached
    public class AgencyClient
    {
        private readonly ApiClient _api;

        public AgencyClient(ApiClient api)
        {
            _api = api;
        }

        public Task<ApiResponse<List<AgencyDto>>> ListAsync()
        {
            return _api.GetAsync<List<AgencyDto>>("api/agencies");
        }

        // Active plans, for the plan dropdown
        public Task<ApiResponse<List<PlanDto>>> PlansAsync()
        {
            return _api.GetAsync<List<PlanDto>>("api/agencies/plans");
        }

        // country is the two-letter code ("PH"). Give the connection string, or the server and database name.
        public Task<ApiResponse<int>> CreateAsync(string code, string name, string country, string connectionString, string serverName,
                                                  string databaseName, int planId, string adminFullName, string adminPassword)
        {
            return _api.PostAsync<int>("api/agencies", new
            {
                Code = code,
                Name = name,
                Country = country,
                ConnectionString = connectionString,
                ServerName = serverName,
                DatabaseName = databaseName,
                PlanId = planId,
                AdminFullName = adminFullName,
                AdminPassword = adminPassword
            });
        }

        // Suspending an agency stops everyone in it from logging in
        public Task<ApiResponse<object>> SetActiveAsync(int companyId, bool isActive)
        {
            return _api.PutAsync("api/agencies/" + companyId + "/active?isActive=" + (isActive ? "true" : "false"), new object());
        }

        // Name and country only. The code never changes.
        public Task<ApiResponse<object>> UpdateAsync(int companyId, string name, string country)
        {
            return _api.PutAsync("api/agencies/" + companyId, new { Name = name, Country = country });
        }

        public Task<ApiResponse<List<ConnectionDto>>> ConnectionsAsync()
        {
            return _api.GetAsync<List<ConnectionDto>>("api/agencies/connections");
        }

        public Task<ApiResponse<ConnectionTestDto>> TestAsync(int companyId)
        {
            return _api.PostAsync<ConnectionTestDto>("api/agencies/" + companyId + "/test", new object());
        }

        // The API tests the connection string before it saves it
        public Task<ApiResponse<object>> UpdateConnectionAsync(int companyId, string connectionString)
        {
            return _api.PutAsync("api/agencies/" + companyId + "/connection", new { ConnectionString = connectionString });
        }
    }
}