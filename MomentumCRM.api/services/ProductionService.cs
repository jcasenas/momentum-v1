using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.services
{
    // The production workflow for the logged-in user's tenant.
    // Admin and Manager assign the team and review. Staff only act on the deliverables they are assigned to.
    // Admin sees everything, a Manager the deliverables of their branch's customers, Staff only their own tasks.
    public class ProductionService
    {
        private readonly UserSession _session;
        private readonly ProductionRepository _repo;

        public ProductionService(TenantCrmDbContext ctx, UserSession session)
        {
            _session = session;
            _repo = new ProductionRepository(ctx);
        }

        private bool IsReviewer => _session.Role == Role.Admin || _session.Role == Role.Manager;

        private bool InScope(Customer? c)
        {
            return c != null && (_session.Role == Role.Admin || c.BranchId == _session.BranchId);
        }

        public List<DeliverableDto> List(int? branchId)
        {
            List<Deliverable> rows;
            if (_session.Role == Role.Staff) rows = _repo.GetAll(null, _session.EmployeeId);
            else rows = _repo.GetAll(_session.Role == Role.Admin ? branchId : _session.BranchId, null);

            return rows.Select(ToDto).ToList();
        }

        public List<StaffOptionDto> Staff()
        {
            return _repo.GetStaff()
                .Select(e => new StaffOptionDto { Id = e.EmployeeId, Name = e.FullName, StaffType = e.StaffType })
                .ToList();
        }

        // =============== assign the team ===============
        public int? Create(DeliverableDto dto, List<string> errors)
        {
            errors.AddRange(DeliverableRules.ValidateAssignment(dto, true));
            if (errors.Count == 0)
            {
                var request = _repo.FindRequest(dto.ContentRequestId);
                if (request == null || !InScope(request.Customer)) errors.Add("Select a valid request.");
                else if (request.Status != ContentRequestStatus.Approved) errors.Add("Only an approved request can be produced.");
                else if (request.Customer!.Status == CustomerStatus.Paused) errors.Add("Work for this customer is paused until their overdue payment is settled.");
            }
            if (errors.Count == 0) CheckTeam(dto, errors);
            if (errors.Count > 0) return null;

            return _repo.Add(new Deliverable
            {
                ContentRequestId = dto.ContentRequestId,
                Platforms = dto.Platforms.Select(p => p.Platform).Distinct()
                    .Select(p => new DeliverablePlatform { Platform = p }).ToList(),
                Title = string.IsNullOrWhiteSpace(dto.Title) ? null : dto.Title.Trim(),
                VideographerId = dto.VideographerId,
                EditorId = dto.EditorId,
                SocialMediaManagerId = dto.SocialMediaManagerId
            });
        }

        // Change the platforms, title or team. false = not found.
        public bool Update(int deliverableId, DeliverableDto dto, List<string> errors)
        {
            var d = _repo.Find(deliverableId);
            if (d == null || !InScope(d.ContentRequest?.Customer)) return false;

            if (d.Status == DeliverableStatus.Scheduled)
            {
                errors.Add("A scheduled deliverable can't be changed.");
                return true;
            }

            dto.ContentRequestId = d.ContentRequestId;
            errors.AddRange(DeliverableRules.ValidateAssignment(dto, false));
            if (errors.Count == 0) CheckTeam(dto, errors);
            if (errors.Count > 0) return true;

            bool platformsChanged = SyncPlatforms(d, dto.Platforms.Select(p => p.Platform).Distinct().ToList());
            d.Title = string.IsNullOrWhiteSpace(dto.Title) ? null : dto.Title.Trim();
            d.VideographerId = dto.VideographerId;
            d.EditorId = dto.EditorId;
            d.SocialMediaManagerId = dto.SocialMediaManagerId;
            Touch(d);

            // The captions were written for other platforms, so the manager has to redo them
            if (platformsChanged && d.Status == DeliverableStatus.CaptionReview)
                Move(d, DeliverableStatus.Approved, "The platforms changed. Please update the captions.");

            _repo.Save();
            return true;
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

        // Only before any work has started
        public bool Delete(int deliverableId, List<string> errors)
        {
            var d = _repo.Find(deliverableId);
            if (d == null || !InScope(d.ContentRequest?.Customer)) return false;

            if (d.Status != DeliverableStatus.Assigned)
            {
                errors.Add("Only a deliverable that hasn't started can be deleted.");
                return true;
            }

            _repo.Remove(d);
            return true;
        }

        // Each of the three people must be active Staff of the right type
        private void CheckTeam(DeliverableDto dto, List<string> errors)
        {
            CheckMember(dto.VideographerId, StaffType.Videographer, "videographer", errors);
            CheckMember(dto.EditorId, StaffType.Editor, "editor", errors);
            CheckMember(dto.SocialMediaManagerId, StaffType.SocialMediaManager, "social media manager", errors);
        }

        private void CheckMember(int employeeId, StaffType type, string label, List<string> errors)
        {
            var e = _repo.FindEmployee(employeeId);
            if (e == null || !e.IsActive || e.Role != Role.Staff || e.StaffType != type)
                errors.Add("Select a " + label + ".");
        }

        // =============== the steps ===============
        // false = not found (or not yours to see). Problems go to errors.
        public bool Act(int deliverableId, DeliverableActionRequest req, List<string> errors)
        {
            var d = _repo.Find(deliverableId);
            if (d == null || !CanSee(d)) return false;

            // Lapse policy: no step moves forward while the customer's work is paused for an overdue payment
            if (d.ContentRequest?.Customer?.Status == CustomerStatus.Paused)
            {
                errors.Add("Work for this customer is paused until their overdue payment is settled.");
                return true;
            }

            errors.AddRange(DeliverableRules.ValidateAction(req, DateTime.Today));
            if (errors.Count > 0) return true;

            switch (req.Action)
            {
                case DeliverableAction.SubmitFootage:
                    if (!Allowed(d, DeliverableStatus.Assigned, d.VideographerId, errors)) return true;
                    d.RawFootageLink = req.Link!.Trim();
                    Move(d, DeliverableStatus.Filmed, null);
                    break;

                case DeliverableAction.StartEditing:
                    if (!Allowed(d, DeliverableStatus.Filmed, d.EditorId, errors)) return true;
                    Move(d, DeliverableStatus.InEditing, d.ReviewNote);
                    break;

                case DeliverableAction.SubmitEdit:
                    if (!Allowed(d, DeliverableStatus.InEditing, d.EditorId, errors)) return true;
                    d.EditedVideoLink = req.Link!.Trim();
                    Move(d, DeliverableStatus.ForApproval, null);
                    break;

                case DeliverableAction.ApproveVideo:
                    if (!AllowedReviewer(d, DeliverableStatus.ForApproval, errors)) return true;
                    Move(d, DeliverableStatus.Approved, null);
                    break;

                case DeliverableAction.RejectVideo:
                    if (!AllowedReviewer(d, DeliverableStatus.ForApproval, errors)) return true;
                    Move(d, DeliverableStatus.InEditing, req.Note!.Trim());
                    break;

                case DeliverableAction.SubmitCaption:
                    if (!Allowed(d, DeliverableStatus.Approved, d.SocialMediaManagerId, errors)) return true;
                    if (!ApplyCaptions(d, req.Platforms!, errors)) return true;
                    Move(d, DeliverableStatus.CaptionReview, null);
                    break;

                case DeliverableAction.ApproveCaption:
                    if (!AllowedReviewer(d, DeliverableStatus.CaptionReview, errors)) return true;
                    if (d.Platforms.Any(p => string.IsNullOrWhiteSpace(p.Caption) || p.PostAt == null))
                    {
                        errors.Add("Every platform needs a caption and a posting time first.");
                        return true;
                    }
                    Move(d, DeliverableStatus.Scheduled, null);
                    break;

                case DeliverableAction.RejectCaption:
                    if (!AllowedReviewer(d, DeliverableStatus.CaptionReview, errors)) return true;
                    Move(d, DeliverableStatus.Approved, req.Note!.Trim());
                    break;
            }

            _repo.Save();
            return true;
        }

        // The captions must cover every platform of the deliverable, no more and no fewer
        private static bool ApplyCaptions(Deliverable d, List<DeliverablePlatformDto> entries, List<string> errors)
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

        // Staff see their own tasks; Manager and Admin see what is in their scope
        private bool CanSee(Deliverable d)
        {
            if (_session.Role == Role.Staff)
                return d.VideographerId == _session.EmployeeId || d.EditorId == _session.EmployeeId || d.SocialMediaManagerId == _session.EmployeeId;
            return InScope(d.ContentRequest?.Customer);
        }

        // A Staff step: it must be in the right status and the person must be the one assigned to that step
        private bool Allowed(Deliverable d, DeliverableStatus needed, int assignedId, List<string> errors)
        {
            if (_session.Role != Role.Staff || assignedId != _session.EmployeeId)
                errors.Add("This step is for the person assigned to it.");
            else if (d.Status != needed)
                errors.Add("This deliverable is no longer at that step. Refresh the list.");
            return errors.Count == 0;
        }

        private bool AllowedReviewer(Deliverable d, DeliverableStatus needed, List<string> errors)
        {
            if (!IsReviewer)
                errors.Add("Only a Manager or Admin can review.");
            else if (d.Status != needed)
                errors.Add("This deliverable is no longer waiting for review. Refresh the list.");
            return errors.Count == 0;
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

        private static DeliverableDto ToDto(Deliverable d)
        {
            return new DeliverableDto
            {
                DeliverableId = d.DeliverableId,
                ContentRequestId = d.ContentRequestId,
                CustomerName = d.ContentRequest?.Customer?.Name ?? "",
                Brief = d.ContentRequest?.Brief ?? "",
                DueDate = d.ContentRequest?.DueDate,
                Platforms = d.Platforms.OrderBy(p => p.Platform)
                    .Select(p => new DeliverablePlatformDto { Platform = p.Platform, Caption = p.Caption, PostAt = p.PostAt })
                    .ToList(),
                Title = d.Title,
                VideographerId = d.VideographerId,
                VideographerName = d.Videographer?.FullName ?? "",
                EditorId = d.EditorId,
                EditorName = d.Editor?.FullName ?? "",
                SocialMediaManagerId = d.SocialMediaManagerId,
                SocialMediaManagerName = d.SocialMediaManager?.FullName ?? "",
                RawFootageLink = d.RawFootageLink,
                EditedVideoLink = d.EditedVideoLink,
                Caption = d.Platforms.OrderBy(p => p.Platform).Select(p => p.Caption).FirstOrDefault(c => !string.IsNullOrWhiteSpace(c)),
                ScheduledDate = d.Platforms.Where(p => p.PostAt != null).Min(p => p.PostAt),
                Status = d.Status,
                ReviewNote = d.ReviewNote,
                UpdatedAt = d.UpdatedAt
            };
        }
    }
}