using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // Super Admin only: the subscription plans agencies can have
    [ApiController]
    [Authorize(Roles = "SuperAdmin")]
    [Route("api/plans")]
    public class PlansController : ControllerBase
    {
        private readonly PlanAdminService _plans;

        public PlansController(MasterCrmDbContext master)
        {
            _plans = new PlanAdminService(master);
        }

        // GET api/plans?archived=false   (the plans, with how many agencies use each)
        [HttpGet]
        public ActionResult<List<PlanDto>> List(bool archived = false)
        {
            return _plans.List(archived);
        }

        // POST api/plans   (returns the new id)
        [HttpPost]
        public ActionResult<int> Add(PlanDto dto)
        {
            var errors = new List<string>();
            int? id = _plans.Add(dto, errors);
            if (id == null) return BadRequest(new ErrorResponse { Errors = errors });
            return id.Value;
        }

        // PUT api/plans/2
        [HttpPut("{id}")]
        public IActionResult Update(int id, PlanDto dto)
        {
            var errors = new List<string>();
            if (!_plans.Update(id, dto, errors)) return NotFound();
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            return NoContent();
        }

        // PUT api/plans/2/archive?archived=true   (archived=false restores it)
        [HttpPut("{id}/archive")]
        public IActionResult Archive(int id, bool archived = true)
        {
            if (!_plans.SetArchived(id, archived)) return NotFound();
            return NoContent();
        }
    }
}