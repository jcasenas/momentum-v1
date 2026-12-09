using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // Notices about overdue payments and payment void requests. The Admin sees theirs and decides on them.
    // A Manager sees only the answers to their own void requests, and can mark them as noted.
    [ApiController]
    [Authorize]
    [Route("api/notifications")]
    public class NotificationsController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;

        public NotificationsController(TenantDbContextFactory tenants)
        {
            _tenants = tenants;
        }

        // GET api/notifications?openOnly=true&branchId=2
        [HttpGet]
        public ActionResult<List<NotificationDto>> List(bool openOnly = true, int? branchId = null)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new LapseService(ctx, session).List(openOnly, branchId);
        }

        // GET api/notifications/unread-count
        [HttpGet("unread-count")]
        public ActionResult<int> UnreadCount()
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new LapseService(ctx, session).UnreadCount();
        }

        // PUT api/notifications/read-all
        [HttpPut("read-all")]
        public IActionResult ReadAll()
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            new LapseService(ctx, session).MarkAllRead();
            return NoContent();
        }

        // PUT api/notifications/5/approve   (pause the work, or end the contract)
        [HttpPut("{id}/approve")]
        public IActionResult Approve(int id)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            if (!new LapseService(ctx, session).Approve(id, errors)) return NotFound();
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            return NoContent();
        }

        // PUT api/notifications/5/dismiss
        [HttpPut("{id}/dismiss")]
        public IActionResult Dismiss(int id)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            if (!new LapseService(ctx, session).Dismiss(id, errors)) return NotFound();
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            return NoContent();
        }

        // POST api/notifications/check   (look for late payments now; returns how many new notices were raised)
        [HttpPost("check")]
        public ActionResult<int> Check()
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new LapseService(ctx, session).Check();
        }
    }
}