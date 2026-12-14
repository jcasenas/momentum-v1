using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.enums;
using MomentumCRM.domain.entities;

namespace MomentumCRM.api.Controllers
{
    // The sync status is visible to everyone who is logged in; running it by hand is for Admin and Super Admin
    [ApiController]
    [Authorize]
    [Route("api/sync")]
    public class SyncController : ControllerBase
    {
        private readonly SyncService _sync;

        public SyncController(SyncService sync)
        {
            _sync = sync;
        }

        // GET api/sync/status
        [HttpGet("status")]
        public ActionResult<SyncStatus> Status()
        {
            return _sync.GetStatus();
        }

        // POST api/sync/run
        [HttpPost("run")]
        public async Task<ActionResult<SyncStatus>> Run()
        {
            var session = TokenService.ReadSession(User);
            if (!session.IsSuperAdmin && session.Role != Role.Admin) return Forbid();

            return await _sync.RunAsync();
        }
    }
}