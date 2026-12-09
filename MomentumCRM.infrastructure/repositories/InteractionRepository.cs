using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;
using System.Collections.Generic;
using System.Linq;

namespace MomentumCRM.infrastructure.repositories
{
    // Data access for CustomerInteractions. The rules (who logged it, when it was resolved) live in the API service.
    public class InteractionRepository
    {
        private readonly TenantCrmDbContext _ctx;

        public InteractionRepository(TenantCrmDbContext ctx)
        {
            _ctx = ctx;
        }

        // READ: one kind at a time, newest first. branchId null = every branch.
        // archived false = the normal list, true = archived records only.
        public List<CustomerInteraction> GetAll(InteractionKind kind, int? branchId, bool archived = false)
        {
            IQueryable<CustomerInteraction> query = _ctx.CustomerInteractions
                .AsNoTracking()
                .Include(i => i.Customer)
                .Include(i => i.LoggedBy)
                .Include(i => i.ResolvedBy)
                .Where(i => i.IsArchived == archived);

            switch (kind)
            {
                case InteractionKind.Inquiry:
                    query = query.Where(i => i.Type == InteractionType.Inquiry);
                    break;
                case InteractionKind.Complaint:
                    query = query.Where(i => i.Type == InteractionType.Feedback && i.Sentiment == Sentiment.Negative);
                    break;
                default:
                    query = query.Where(i => i.Type == InteractionType.Feedback && i.Sentiment == Sentiment.Positive);
                    break;
            }

            if (branchId != null)
                query = query.Where(i => i.Customer != null && i.Customer.BranchId == branchId);

            return query
                .OrderByDescending(i => i.DateLogged)
                .ToList();
        }

        // Tracked, so changes are saved by Save()
        public CustomerInteraction? Find(int interactionId)
        {
            return _ctx.CustomerInteractions.Find(interactionId);
        }

        // CREATE
        public int Add(CustomerInteraction interaction)
        {
            _ctx.CustomerInteractions.Add(interaction);
            _ctx.SaveChanges();
            return interaction.InteractionId;
        }

        // UPDATE (also used to archive and restore): saves the changes made to a record returned by Find()
        public void Save()
        {
            _ctx.SaveChanges();
        }
    }
}