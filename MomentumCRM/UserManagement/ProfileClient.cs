using System.Threading.Tasks;
using MomentumCRM.domain.entities;
using MomentumCRM.Models;

namespace MomentumCRM.Services
{
    public class ProfileClient
    {
        private readonly ApiClient _api;

        public ProfileClient(ApiClient api)
        {
            _api = api;
        }

        // The logged-in person's own details (agency users only; the Super Admin has no agency profile).
        // Username, BranchName and CompanyName are filled in for the page.
        public Task<ApiResponse<Employee>> GetAsync()
        {
            return _api.GetAsync<Employee>("api/profile");
        }
    }
}