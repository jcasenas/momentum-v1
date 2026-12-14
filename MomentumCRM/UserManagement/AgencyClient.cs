using System.Collections.Generic;
using System.Threading.Tasks;
using MomentumCRM.domain.entities;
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

        public Task<ApiResponse<List<Company>>> ListAsync()
        {
            return _api.GetAsync<List<Company>>("api/agencies");
        }

        // Active plans, for the plan dropdown
        public Task<ApiResponse<List<SubscriptionPlan>>> PlansAsync()
        {
            return _api.GetAsync<List<SubscriptionPlan>>("api/agencies/plans");
        }

        // x holds CompanyCode, CompanyName, Country (two-letter code), PlanId, AdminFullName, AdminPassword,
        // and either ConnectionString or ServerName and DatabaseName.
        public Task<ApiResponse<int>> CreateAsync(Company x)
        {
            return _api.PostAsync<int>("api/agencies", x);
        }

        // Suspending an agency stops everyone in it from logging in
        public Task<ApiResponse<object>> SetActiveAsync(int companyId, bool isActive)
        {
            return _api.PutAsync("api/agencies/" + companyId + "/active?isActive=" + (isActive ? "true" : "false"), new object());
        }

        // Name and country only. The code never changes.
        public Task<ApiResponse<object>> UpdateAsync(Company x)
        {
            return _api.PutAsync("api/agencies/" + x.CompanyId, x);
        }

        // One row per agency database: AgencyName, AgencyCode, ServerName, DatabaseName, Source
        public Task<ApiResponse<List<CompanyDatabase>>> ConnectionsAsync()
        {
            return _api.GetAsync<List<CompanyDatabase>>("api/agencies/connections");
        }

        // The answer holds IsConnected and Message
        public Task<ApiResponse<CompanyDatabase>> TestAsync(int companyId)
        {
            return _api.PostAsync<CompanyDatabase>("api/agencies/" + companyId + "/test", new object());
        }

        // The API tests the connection string before it saves it
        public Task<ApiResponse<object>> UpdateConnectionAsync(int companyId, string connectionString)
        {
            return _api.PutAsync("api/agencies/" + companyId + "/connection", new CompanyDatabase { ConnectionString = connectionString });
        }
    }
}