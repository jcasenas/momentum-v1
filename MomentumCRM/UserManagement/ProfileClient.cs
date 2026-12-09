using System.Threading.Tasks;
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

        // The logged-in person's own details (agency users only; the Super Admin has no agency profile)
        public Task<ApiResponse<ProfileDto>> GetAsync()
        {
            return _api.GetAsync<ProfileDto>("api/profile");
        }
    }
}