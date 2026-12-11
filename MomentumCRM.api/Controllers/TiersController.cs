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
    // Admin and Manager can read tiers (for the retainer dropdown). Only Admin can change them.
    [ApiController]
    [Authorize]
    [Route("api/tiers")]
    public class TiersController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;

        public TiersController(TenantDbContextFactory tenants)
        {
            _tenants = tenants;
        }

        // GET api/tiers?activeOnly=true
        [HttpGet]
        public ActionResult<List<RetainerTier>> List(bool activeOnly, bool archived = false)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new AgreementRepository(ctx).GetTiers(activeOnly, archived);
        }

        // POST api/tiers   (returns the new id)
        [HttpPost]
        public ActionResult<int> Add(RetainerTier x)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new AgreementRepository(ctx);

            var errors = Problems(repo, x, 0);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            return repo.AddTier(new RetainerTier
            {
                Name = x.Name.Trim(),
                MonthlyFee = x.MonthlyFee,
                VideosPerMonth = x.VideosPerMonth,
                IsActive = x.IsActive
            });
        }

        // PUT api/tiers/3
        [HttpPut("{id}")]
        public IActionResult Update(int id, RetainerTier x)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new AgreementRepository(ctx);

            var tier = repo.FindTier(id);
            if (tier == null) return NotFound();

            var errors = Problems(repo, x, id);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            tier.Name = x.Name.Trim();
            tier.MonthlyFee = x.MonthlyFee;
            tier.VideosPerMonth = x.VideosPerMonth;
            tier.IsActive = x.IsActive;
            repo.Save();
            return NoContent();
        }

        // PUT api/tiers/5/archive?archived=true   (archived=false restores it)
        // Tiers are never removed: archiving hides them, restoring brings them back.
        [HttpPut("{id}/archive")]
        public IActionResult Archive(int id, bool archived = true)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new AgreementRepository(ctx);

            var tier = repo.FindTier(id);
            if (tier == null) return NotFound();

            tier.IsArchived = archived;
            repo.Save();
            return NoContent();
        }

        private static List<string> Problems(AgreementRepository repo, RetainerTier x, int tierId)
        {
            var errors = AgreementRules.ValidateTier(x);
            if (errors.Count == 0 && repo.TierNameExists(x.Name.Trim(), tierId))
                errors.Add("A tier with this name already exists.");
            return errors;
        }
    }
}