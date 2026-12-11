using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.Controllers
{
    // Admin and Manager can read promotions (for the retainer dropdown). Only Admin can change them.
    [ApiController]
    [Authorize]
    [Route("api/promotions")]
    public class PromotionsController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;

        public PromotionsController(TenantDbContextFactory tenants)
        {
            _tenants = tenants;
        }

        // GET api/promotions?activeOnly=true
        [HttpGet]
        public ActionResult<List<Promotion>> List(bool activeOnly)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new PromotionRepository(ctx).GetAll(activeOnly).Select(ForScreen).ToList();
        }

        // POST api/promotions   (returns the new id)
        [HttpPost]
        public ActionResult<int> Add(Promotion x)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new PromotionRepository(ctx);

            var errors = Problems(repo, x);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            return repo.Add(new Promotion
            {
                Name = x.Name.Trim(),
                PercentOff = x.PercentOff,
                StartDate = x.StartDate.Date,
                EndDate = x.EndDate.Date,
                RetainerTierId = x.RetainerTierId,
                IsActive = x.IsActive
            });
        }

        // PUT api/promotions/4
        [HttpPut("{id}")]
        public IActionResult Update(int id, Promotion x)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new PromotionRepository(ctx);

            var p = repo.Find(id);
            if (p == null) return NotFound();

            var errors = Problems(repo, x);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            p.Name = x.Name.Trim();
            p.PercentOff = x.PercentOff;
            p.StartDate = x.StartDate.Date;
            p.EndDate = x.EndDate.Date;
            p.RetainerTierId = x.RetainerTierId;
            p.IsActive = x.IsActive;
            repo.Save();
            return NoContent();
        }

        // PUT api/promotions/4/active?isActive=false   (the on/off switch in the table)
        [HttpPut("{id}/active")]
        public IActionResult SetActive(int id, bool isActive)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new PromotionRepository(ctx);

            var p = repo.Find(id);
            if (p == null) return NotFound();

            p.IsActive = isActive;
            repo.Save();
            return NoContent();
        }

        // DELETE api/promotions/4
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new PromotionRepository(ctx);

            var p = repo.Find(id);
            if (p == null) return NotFound();

            if (repo.InUse(id))
                return Conflict(new ErrorResponse
                {
                    Errors = new List<string> { "This promotion is used by retainers. Switch it off instead of deleting it." }
                });

            repo.Remove(p);
            return NoContent();
        }

        private static List<string> Problems(PromotionRepository repo, Promotion x)
        {
            var errors = PromotionRules.Validate(x);
            if (errors.Count == 0 && x.RetainerTierId != null && repo.FindTier(x.RetainerTierId.Value) == null)
                errors.Add("Select a valid tier, or choose all tiers.");
            return errors;
        }

        // Tier name for the screen; the navigation property is cleared
        private static Promotion ForScreen(Promotion p)
        {
            p.TierName = p.Tier?.Name;
            p.Tier = null;
            return p;
        }
    }
}