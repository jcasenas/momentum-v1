using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // Super Admin only: every agency on the platform, and how each one's database is reached
    [ApiController]
    [Authorize(Roles = "SuperAdmin")]
    [Route("api/agencies")]
    public class AgenciesController : ControllerBase
    {
        private readonly AgencyService _agencies;

        public AgenciesController(MasterCrmDbContext master, TenantDbContextFactory tenants, UserManager<IdentityUser> users,
                                  IConfiguration config, StoredTenantConnections stored)
        {
            _agencies = new AgencyService(master, tenants, users, config, stored);
        }

        // GET api/agencies
        [HttpGet]
        public async Task<ActionResult<List<AgencyDto>>> List()
        {
            return await _agencies.ListAsync();
        }

        // GET api/agencies/plans   (active plans, for the plan dropdown)
        [HttpGet("plans")]
        public async Task<ActionResult<List<PlanDto>>> Plans()
        {
            return await _agencies.PlansAsync();
        }

        // POST api/agencies   (returns the new company id)
        [HttpPost]
        public async Task<ActionResult<int>> Create(AgencyCreateRequest request)
        {
            var errors = new List<string>();
            int? id = await _agencies.CreateAsync(request, errors);
            if (id == null) return BadRequest(new ErrorResponse { Errors = errors });
            return id.Value;
        }

        // PUT api/agencies/5/active?isActive=false
        [HttpPut("{id}/active")]
        public async Task<IActionResult> SetActive(int id, bool isActive)
        {
            if (!await _agencies.SetActiveAsync(id, isActive)) return NotFound();
            return NoContent();
        }

        // PUT api/agencies/5   (name and country; the code never changes)
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, AgencyUpdateRequest request)
        {
            var errors = new List<string>();
            if (!await _agencies.UpdateAsync(id, request, errors)) return NotFound();
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            return NoContent();
        }

        // GET api/agencies/connections
        [HttpGet("connections")]
        public async Task<ActionResult<List<ConnectionDto>>> Connections()
        {
            return await _agencies.ConnectionsAsync();
        }

        // POST api/agencies/5/test
        [HttpPost("{id}/test")]
        public async Task<ActionResult<ConnectionTestDto>> Test(int id)
        {
            return await _agencies.TestAsync(id);
        }

        // PUT api/agencies/5/connection
        [HttpPut("{id}/connection")]
        public async Task<IActionResult> UpdateConnection(int id, ConnectionRequest request)
        {
            var errors = new List<string>();
            if (!await _agencies.UpdateConnectionAsync(id, request.ConnectionString, errors)) return NotFound();
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            return NoContent();
        }
    }
}