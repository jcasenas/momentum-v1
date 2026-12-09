using System;
using System.Collections.Generic;
using System.Threading.Tasks;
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
        public Task<ApiResponse<List<DeliverableDto>>> ListAsync(int? branchId)
        {
            string url = "api/production";
            if (branchId.HasValue) url += "?branchId=" + branchId.Value;
            return _api.GetAsync<List<DeliverableDto>>(url);
        }

        // Active Staff for the team dropdowns
        public Task<ApiResponse<List<StaffOption>>> StaffAsync()
        {
            return _api.GetAsync<List<StaffOption>>("api/production/staff");
        }

        public Task<ApiResponse<int>> CreateAsync(DeliverableDto x)
        {
            return _api.PostAsync<int>("api/production", x);
        }

        public Task<ApiResponse<object>> UpdateAsync(DeliverableDto x)
        {
            return _api.PutAsync("api/production/" + x.DeliverableId, x);
        }

        public Task<ApiResponse<object>> DeleteAsync(int id)
        {
            return _api.DeleteAsync("api/production/" + id);
        }

        // action is one of: SubmitFootage, StartEditing, SubmitEdit, ApproveVideo, RejectVideo,
        // ApproveCaption, RejectCaption. Captions go through SubmitCaptionAsync, so caption and scheduledDate stay empty here.
        public Task<ApiResponse<object>> ActAsync(int id, string action, string link, string caption, DateTime? scheduledDate, string note)
        {
            return _api.PostAsync<object>("api/production/" + id + "/action",
                new { Action = action, Link = link, Note = note });
        }

        // One entry per platform of the deliverable, each with its caption and posting date and time
        public Task<ApiResponse<object>> SubmitCaptionAsync(int id, List<DeliverablePlatformDto> platforms)
        {
            return _api.PostAsync<object>("api/production/" + id + "/action",
                new { Action = "SubmitCaption", Platforms = platforms });
        }
    }
}