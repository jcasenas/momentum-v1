using System.Collections.Generic;
using System.Threading.Tasks;
using MomentumCRM.domain.entities;
using MomentumCRM.Models;

namespace MomentumCRM.Services
{
    public class ProductionClient
    {
        private readonly ApiClient _api;

        public ProductionClient(ApiClient api)
        {
            _api = api;
        }

        // Staff get their own tasks. Manager and Admin get the deliverables in their scope.
        public Task<ApiResponse<List<Deliverable>>> ListAsync(int? branchId)
        {
            string url = "api/production";
            if (branchId.HasValue) url += "?branchId=" + branchId.Value;
            return _api.GetAsync<List<Deliverable>>(url);
        }

        // Active Staff for the team dropdowns (only EmployeeId, FullName and StaffType are filled)
        public Task<ApiResponse<List<Employee>>> StaffAsync()
        {
            return _api.GetAsync<List<Employee>>("api/production/staff");
        }

        public Task<ApiResponse<int>> CreateAsync(Deliverable x)
        {
            return _api.PostAsync<int>("api/production", x);
        }

        public Task<ApiResponse<object>> UpdateAsync(Deliverable x)
        {
            return _api.PutAsync("api/production/" + x.DeliverableId, x);
        }

        public Task<ApiResponse<object>> DeleteAsync(int id)
        {
            return _api.DeleteAsync("api/production/" + id);
        }

        // action is one of: SubmitFootage, StartEditing, SubmitEdit, ApproveVideo, RejectVideo, ApproveCaption, RejectCaption.
        // link is the footage link (SubmitFootage) or the edited video link (SubmitEdit). note is the reason when sending it back.
        // Captions go through SubmitCaptionAsync.
        public Task<ApiResponse<object>> ActAsync(int id, string action, string link, string note)
        {
            var body = new Deliverable { ReviewNote = note };
            if (action == "SubmitFootage") body.RawFootageLink = link;
            else if (action == "SubmitEdit") body.EditedVideoLink = link;

            return _api.PostAsync<object>("api/production/" + id + "/" + action, body);
        }

        // One entry per platform of the deliverable, each with its caption and posting date and time
        public Task<ApiResponse<object>> SubmitCaptionAsync(int id, List<DeliverablePlatform> platforms)
        {
            var body = new Deliverable { Platforms = platforms };
            return _api.PostAsync<object>("api/production/" + id + "/SubmitCaption", body);
        }
    }
}