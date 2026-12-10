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
    // The production workflow for the logged-in user's tenant. The logic lives here, over the repository.
    // Everyone in an agency can use it, but Staff only see and act on their own tasks.
    // Admin and Manager assign the team and review. Admin sees everything, a Manager the deliverables of their
    // branch's customers, Staff only their own tasks.
    [ApiController]
    [Authorize]
    [Route("api/production")]
    public class ProductionController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;

        public ProductionController(TenantDbContextFactory tenants)
        {
            _tenants = tenants;
        }

        // GET api/production?branchId=2
        [HttpGet]
        public ActionResult<List<Deliverable>> List(int? branchId)
        {
            var session = TokenService.ReadSession(User);
            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new ProductionRepository(ctx);

            List<Deliverable> rows;
            if (session.Role == Role.Staff) rows = repo.GetAll(null, session.EmployeeId);
            else rows = repo.GetAll(session.Role == Role.Admin ? branchId : session.BranchId, null);

            return rows.Select(ForScreen).ToList();
        }

        // GET api/production/staff   (for the team dropdowns: only EmployeeId, FullName and StaffType are filled)
        [HttpGet("staff")]
        public ActionResult<List<Employee>> Staff()
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new ProductionRepository(ctx);
            return repo.GetStaff()
                .Select(e => new Employee { EmployeeId = e.EmployeeId, FullName = e.FullName, StaffType = e.StaffType })
                .ToList();
        }

        // POST api/production   (returns the new id)
        // The screen sends ContentRequestId, Platforms (just the platform names), Title and the three team ids.
        [HttpPost]
        public ActionResult<int> Create(Deliverable request)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new ProductionRepository(ctx);

            var errors = DeliverableRules.ValidateAssignment(request, true);
            if (errors.Count == 0)
            {
                var contentRequest = repo.FindRequest(request.ContentRequestId);
                if (contentRequest == null || !InScope(session, contentRequest.Customer)) errors.Add("Select a valid request.");
                else if (contentRequest.Status != ContentRequestStatus.Approved) errors.Add("Only an approved request can be produced.");
                else if (contentRequest.Customer!.Status == CustomerStatus.Paused) errors.Add("Work for this customer is paused until their overdue payment is settled.");
            }
            if (errors.Count == 0) CheckTeam(repo, request, errors);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            return repo.Add(new Deliverable
            {
                ContentRequestId = request.ContentRequestId,
                Platforms = request.Platforms.Select(p => p.Platform).Distinct()
                    .Select(p => new DeliverablePlatform { Platform = p }).ToList(),
                Title = string.IsNullOrWhiteSpace(request.Title) ? null : request.Title.Trim(),
                VideographerId = request.VideographerId,
                EditorId = request.EditorId,
                SocialMediaManagerId = request.SocialMediaManagerId
            });
        }

        // PUT api/production/7   (change the platforms, title or team)
        [HttpPut("{id}")]
        public IActionResult Update(int id, Deliverable request)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new ProductionRepository(ctx);

            var d = repo.Find(id);
            if (d == null || !InScope(session, d.ContentRequest?.Customer)) return NotFound();

            if (d.Status == DeliverableStatus.Scheduled)
                return BadRequest(new ErrorResponse { Errors = new List<string> { "A scheduled deliverable can't be changed." } });

            request.ContentRequestId = d.ContentRequestId;
            var errors = DeliverableRules.ValidateAssignment(request, false);
            if (errors.Count == 0) CheckTeam(repo, request, errors);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            bool platformsChanged = SyncPlatforms(d, request.Platforms.Select(p => p.Platform).Distinct().ToList());
            d.Title = string.IsNullOrWhiteSpace(request.Title) ? null : request.Title.Trim();
            d.VideographerId = request.VideographerId;
            d.EditorId = request.EditorId;
            d.SocialMediaManagerId = request.SocialMediaManagerId;
            Touch(d);

            // The captions were written for other platforms, so the manager has to redo them
            if (platformsChanged && d.Status == DeliverableStatus.CaptionReview)
                Move(d, DeliverableStatus.Approved, "The platforms changed. Please update the captions.");

            repo.Save();
            return NoContent();
        }

        // DELETE api/production/7   (only before any work has started)
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new ProductionRepository(ctx);

            var d = repo.Find(id);
            if (d == null || !InScope(session, d.ContentRequest?.Customer)) return NotFound();

            if (d.Status != DeliverableStatus.Assigned)
                return BadRequest(new ErrorResponse { Errors = new List<string> { "Only a deliverable that hasn't started can be deleted." } });

            repo.Remove(d);
            return NoContent();
        }

        // POST api/production/7/SubmitFootage   body: a Deliverable carrying the details of the step
        //   SubmitFootage: RawFootageLink   SubmitEdit: EditedVideoLink   SubmitCaption: Platforms (caption and PostAt)
        //   RejectVideo / RejectCaption: ReviewNote   StartEditing, ApproveVideo, ApproveCaption: nothing
        [HttpPost("{id}/{step}")]
        public IActionResult Act(int id, DeliverableAction step, Deliverable request)
        {
            var session = TokenService.ReadSession(User);
            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new ProductionRepository(ctx);

            var d = repo.Find(id);
            if (d == null || !CanSee(session, d)) return NotFound();

            // Lapse policy: no step moves forward while the customer's work is paused for an overdue payment
            if (d.ContentRequest?.Customer?.Status == CustomerStatus.Paused)
                return Fail("Work for this customer is paused until their overdue payment is settled.");

            var errors = DeliverableRules.ValidateAction(step, request, DateTime.Today);
            if (errors.Count > 0) return Fail(errors);

            switch (step)
            {
                case DeliverableAction.SubmitFootage:
                    if (!Allowed(session, d, DeliverableStatus.Assigned, d.VideographerId, errors)) return Fail(errors);
                    d.RawFootageLink = request.RawFootageLink!.Trim();
                    Move(d, DeliverableStatus.Filmed, null);
                    break;

                case DeliverableAction.StartEditing:
                    if (!Allowed(session, d, DeliverableStatus.Filmed, d.EditorId, errors)) return Fail(errors);
                    Move(d, DeliverableStatus.InEditing, d.ReviewNote);
                    break;

                case DeliverableAction.SubmitEdit:
                    if (!Allowed(session, d, DeliverableStatus.InEditing, d.EditorId, errors)) return Fail(errors);
                    d.EditedVideoLink = request.EditedVideoLink!.Trim();
                    Move(d, DeliverableStatus.ForApproval, null);
                    break;

                case DeliverableAction.ApproveVideo:
                    if (!AllowedReviewer(session, d, DeliverableStatus.ForApproval, errors)) return Fail(errors);
                    Move(d, DeliverableStatus.Approved, null);
                    break;

                case DeliverableAction.RejectVideo:
                    if (!AllowedReviewer(session, d, DeliverableStatus.ForApproval, errors)) return Fail(errors);
                    Move(d, DeliverableStatus.InEditing, request.ReviewNote!.Trim());
                    break;

                case DeliverableAction.SubmitCaption:
                    if (!Allowed(session, d, DeliverableStatus.Approved, d.SocialMediaManagerId, errors)) return Fail(errors);
                    if (!ApplyCaptions(d, request.Platforms, errors)) return Fail(errors);
                    Move(d, DeliverableStatus.CaptionReview, null);
                    break;

                case DeliverableAction.ApproveCaption:
                    if (!AllowedReviewer(session, d, DeliverableStatus.CaptionReview, errors)) return Fail(errors);
                    if (d.Platforms.Any(p => string.IsNullOrWhiteSpace(p.Caption) || p.PostAt == null))
                        return Fail("Every platform needs a caption and a posting time first.");
                    Move(d, DeliverableStatus.Scheduled, null);
                    break;

                case DeliverableAction.RejectCaption:
                    if (!AllowedReviewer(session, d, DeliverableStatus.CaptionReview, errors)) return Fail(errors);
                    Move(d, DeliverableStatus.Approved, request.ReviewNote!.Trim());
                    break;
            }

            repo.Save();
            return NoContent();
        }

        // ---- who can see and do what ----

        private static bool IsReviewer(UserSession session)
        {
            return session.Role == Role.Admin || session.Role == Role.Manager;
        }

        private static bool InScope(UserSession session, Customer? c)
        {
            return c != null && (session.Role == Role.Admin || c.BranchId == session.BranchId);
        }

        // Staff see their own tasks; Manager and Admin see what is in their scope
        private static bool CanSee(UserSession session, Deliverable d)
        {
            if (session.Role == Role.Staff)
                return d.VideographerId == session.EmployeeId || d.EditorId == session.EmployeeId || d.SocialMediaManagerId == session.EmployeeId;
            return InScope(session, d.ContentRequest?.Customer);
        }

        // A Staff step: it must be in the right status and the person must be the one assigned to that step
        private static bool Allowed(UserSession session, Deliverable d, DeliverableStatus needed, int assignedId, List<string> errors)
        {
            if (session.Role != Role.Staff || assignedId != session.EmployeeId)
                errors.Add("This step is for the person assigned to it.");
            else if (d.Status != needed)
                errors.Add("This deliverable is no longer at that step. Refresh the list.");
            return errors.Count == 0;
        }

        private static bool AllowedReviewer(UserSession session, Deliverable d, DeliverableStatus needed, List<string> errors)
        {
            if (!IsReviewer(session))
                errors.Add("Only a Manager or Admin can review.");
            else if (d.Status != needed)
                errors.Add("This deliverable is no longer waiting for review. Refresh the list.");
            return errors.Count == 0;
        }

        // ---- checks and helpers ----

        // Each of the three people must be active Staff of the right type
        private static void CheckTeam(ProductionRepository repo, Deliverable x, List<string> errors)
        {
            CheckMember(repo, x.VideographerId, StaffType.Videographer, "videographer", errors);
            CheckMember(repo, x.EditorId, StaffType.Editor, "editor", errors);
            CheckMember(repo, x.SocialMediaManagerId, StaffType.SocialMediaManager, "social media manager", errors);
        }

        private static void CheckMember(ProductionRepository repo, int employeeId, StaffType type, string label, List<string> errors)
        {
            var e = repo.FindEmployee(employeeId);
            if (e == null || !e.IsActive || e.Role != Role.Staff || e.StaffType != type)
                errors.Add("Select a " + label + ".");
        }

        // Keep the rows of platforms that stay (with their captions), add the new ones, remove the rest. true = the set changed.
        private static bool SyncPlatforms(Deliverable d, List<Platform> wanted)
        {
            bool changed = false;

            foreach (var row in d.Platforms.Where(p => !wanted.Contains(p.Platform)).ToList())
            {
                d.Platforms.Remove(row);
                changed = true;
            }

            foreach (var platform in wanted)
            {
                if (d.Platforms.Any(p => p.Platform == platform)) continue;
                d.Platforms.Add(new DeliverablePlatform { Platform = platform });
                changed = true;
            }

            return changed;
        }

        // The captions must cover every platform of the deliverable, no more and no fewer
        private static bool ApplyCaptions(Deliverable d, List<DeliverablePlatform> entries, List<string> errors)
        {
            var names = entries.Select(e => e.Platform).ToList();
            if (names.Distinct().Count() != names.Count
                || names.Count != d.Platforms.Count
                || d.Platforms.Any(p => !names.Contains(p.Platform)))
            {
                errors.Add("Write a caption for each platform of this deliverable. Refresh the list.");
                return false;
            }

            foreach (var row in d.Platforms)
            {
                var e = entries.First(x => x.Platform == row.Platform);
                var at = e.PostAt!.Value;
                row.Caption = e.Caption!.Trim();
                row.PostAt = new DateTime(at.Year, at.Month, at.Day, at.Hour, at.Minute, 0);
                row.UpdatedAt = DateTime.UtcNow;
                row.IsSynced = false;
            }
            return true;
        }

        private static void Move(Deliverable d, DeliverableStatus status, string? note)
        {
            d.Status = status;
            d.ReviewNote = note;
            Touch(d);
        }

        private static void Touch(Deliverable d)
        {
            d.UpdatedAt = DateTime.UtcNow;
            d.IsSynced = false;
        }

        private IActionResult Fail(string error)
        {
            return BadRequest(new ErrorResponse { Errors = new List<string> { error } });
        }

        private IActionResult Fail(List<string> errors)
        {
            return BadRequest(new ErrorResponse { Errors = errors });
        }

        // Fill in the names and summaries the screen shows, then drop the linked request, customer and employees so
        // their private fields never leave the server, and so the JSON has no loops.
        private static Deliverable ForScreen(Deliverable d)
        {
            d.CustomerName = d.ContentRequest?.Customer?.Name ?? "";
            d.Brief = d.ContentRequest?.Brief ?? "";
            d.DueDate = d.ContentRequest?.DueDate;
            d.VideographerName = d.Videographer?.FullName ?? "";
            d.EditorName = d.Editor?.FullName ?? "";
            d.SocialMediaManagerName = d.SocialMediaManager?.FullName ?? "";

            d.Platforms = d.Platforms.OrderBy(p => p.Platform).ToList();
            d.Caption = d.Platforms.Select(p => p.Caption).FirstOrDefault(c => !string.IsNullOrWhiteSpace(c));
            d.ScheduledDate = d.Platforms.Where(p => p.PostAt != null).Min(p => p.PostAt);
            foreach (var p in d.Platforms) p.Deliverable = null;

            d.ContentRequest = null;
            d.Videographer = null;
            d.Editor = null;
            d.SocialMediaManager = null;
            return d;
        }
    }
}