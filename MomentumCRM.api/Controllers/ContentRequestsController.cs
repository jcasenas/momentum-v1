using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // Admin and Manager. Only Admin can approve or reject.
    [ApiController]
    [Authorize]
    [Route("api/content-requests")]
    public class ContentRequestsController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;

        public ContentRequestsController(TenantDbContextFactory tenants)
        {
            _tenants = tenants;
        }

        // GET api/content-requests?branchId=2
        [HttpGet]
        public ActionResult<List<ContentRequestDto>> List(int? branchId)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new ContentRequestService(ctx, session).List(branchId);
        }

        // GET api/content-requests/customers   (Active customers for the dropdown)
        [HttpGet("customers")]
        public ActionResult<List<CustomerOptionDto>> Customers()
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new ContentRequestService(ctx, session).Customers();
        }

        // GET api/content-requests/pending-count?branchId=2   (the number on the menu)
        [HttpGet("pending-count")]
        public ActionResult<int> PendingCount(int? branchId)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new ContentRequestService(ctx, session).PendingCount(branchId);
        }

        // POST api/content-requests   (returns the new id)
        [HttpPost]
        public ActionResult<int> Create(ContentRequestDto dto)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            int? id = new ContentRequestService(ctx, session).Create(dto, errors);
            if (id == null) return BadRequest(new ErrorResponse { Errors = errors });
            return id.Value;
        }

        // PUT api/content-requests/8
        [HttpPut("{id}")]
        public IActionResult Update(int id, ContentRequestDto dto)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            if (!new ContentRequestService(ctx, session).Update(id, dto, errors)) return NotFound();
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            return NoContent();
        }

        // PUT api/content-requests/8/cancel
        [HttpPut("{id}/cancel")]
        public IActionResult Cancel(int id)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            if (!new ContentRequestService(ctx, session).Cancel(id, errors)) return NotFound();
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            return NoContent();
        }

        // PUT api/content-requests/8/review   body: { "approve": true, "note": "..." }
        [HttpPut("{id}/review")]
        public IActionResult Review(int id, ReviewRequest review)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            if (!new ContentRequestService(ctx, session).Review(id, review, errors)) return NotFound();
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            return NoContent();
        }
    }
}