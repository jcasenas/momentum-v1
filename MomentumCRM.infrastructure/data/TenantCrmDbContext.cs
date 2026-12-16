using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.entities;
using MomentumCRM.infrastructure.sync;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MomentumCRM.infrastructure.data
{
    // One tenant's database. The same model is used for Tenant A, B and C.
    // Only the tables the first lab exam needs are here; add a DbSet as each module is built.
    public class TenantCrmDbContext : DbContext
    {
        public DbSet<Branch> Branches => Set<Branch>();

        public DbSet<Employee> Employees => Set<Employee>();

        public DbSet<Customer> Customers => Set<Customer>();

        public DbSet<CustomerInteraction> CustomerInteractions => Set<CustomerInteraction>();

        public DbSet<RetainerTier> RetainerTiers => Set<RetainerTier>();

        public DbSet<Promotion> Promotions => Set<Promotion>();

        public DbSet<Retainer> Retainers => Set<Retainer>();

        public DbSet<Contract> Contracts => Set<Contract>();

        public DbSet<Payment> Payments => Set<Payment>();

        public DbSet<ContentRequest> ContentRequests => Set<ContentRequest>();

        public DbSet<Deliverable> Deliverables => Set<Deliverable>();

        public DbSet<DeliverablePlatform> DeliverablePlatforms => Set<DeliverablePlatform>();

        public DbSet<ContentRequestPlatform> ContentRequestPlatforms => Set<ContentRequestPlatform>();

        public DbSet<PaymentPolicy> PaymentPolicies => Set<PaymentPolicy>();

        public DbSet<Notification> Notifications => Set<Notification>();

        public DbSet<RetentionAction> RetentionActions => Set<RetentionAction>();

        public DbSet<ReportExport> ReportExports => Set<ReportExport>();

        public DbSet<PaymentReminder> PaymentReminders => Set<PaymentReminder>();

        public DbSet<SyncTombstone> SyncTombstones => Set<SyncTombstone>();

        public TenantCrmDbContext(DbContextOptions<TenantCrmDbContext> options) : base(options) { }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            SyncStamping.Before(this);
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            SyncStamping.Before(this);
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Branch>(entity =>
            {
                entity.HasKey(x => x.BranchId);

                // screen-only counts for the Settings list, filled in by the API
                entity.Ignore(x => x.UserCount);
                entity.Ignore(x => x.CustomerCount);

                entity.Property(x => x.Name)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(x => x.Location)
                    .HasMaxLength(200);
            });

            builder.Entity<Employee>(entity =>
            {
                entity.HasKey(x => x.EmployeeId);

                // screen-only fields, filled in by the API (Password is never saved here)
                entity.Ignore(x => x.Username);
                entity.Ignore(x => x.Password);
                entity.Ignore(x => x.CurrentPassword);
                entity.Ignore(x => x.BranchName);
                entity.Ignore(x => x.CompanyName);

                entity.Property(x => x.IdentityUserId)
                    .HasMaxLength(450)
                    .IsRequired();

                entity.HasIndex(x => x.IdentityUserId)
                    .IsUnique();

                entity.Property(x => x.FullName)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(x => x.Email)
                    .HasMaxLength(150);

                entity.Property(x => x.MobileNumber)
                    .HasMaxLength(20);

                entity.Property(x => x.Role)
                    .HasConversion<string>()
                    .HasMaxLength(20);

                entity.Property(x => x.StaffType)
                    .HasConversion<string>()
                    .HasMaxLength(30);

                entity.HasOne(x => x.Branch)
                    .WithMany()
                    .HasForeignKey(x => x.BranchId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Only Staff have a StaffType
                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_Employees_StaffType", "[StaffType] IS NULL OR [Role] = 'Staff'"));
            });

            builder.Entity<Customer>(entity =>
            {
                entity.HasKey(x => x.CustomerId);

                // screen-only display fields, filled in by the API
                entity.Ignore(x => x.BranchName);
                entity.Ignore(x => x.ManagerName);
                entity.Ignore(x => x.TierName);
                entity.Ignore(x => x.ContractExpiry);

                entity.Property(x => x.Name)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(x => x.Email)
                    .HasMaxLength(150);

                entity.Property(x => x.MobileNumber)
                    .HasMaxLength(20);

                entity.Property(x => x.InternalNotes)
                    .HasMaxLength(1000);

                entity.Property(x => x.ContentType)
                    .HasConversion<string>()
                    .HasMaxLength(30);

                entity.Property(x => x.Status)
                    .HasConversion<string>()
                    .HasMaxLength(20);

                entity.Property(x => x.DateAdded)
                    .HasColumnType("date");

                entity.HasIndex(x => x.SyncId)
                    .IsUnique();

                entity.HasIndex(x => new { x.ManagerId, x.Status });

                entity.HasOne(x => x.Branch)
                    .WithMany()
                    .HasForeignKey(x => x.BranchId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Manager)
                    .WithMany()
                    .HasForeignKey(x => x.ManagerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<CustomerInteraction>(entity =>
            {
                entity.HasKey(x => x.InteractionId);

                // screen-only display fields, filled in by the API
                entity.Ignore(x => x.CustomerName);
                entity.Ignore(x => x.LoggedByName);
                entity.Ignore(x => x.ResolvedByName);

                entity.Property(x => x.Type)
                    .HasConversion<string>()
                    .HasMaxLength(20);

                entity.Property(x => x.Sentiment)
                    .HasConversion<string>()
                    .HasMaxLength(20);

                entity.Property(x => x.Status)
                    .HasConversion<string>()
                    .HasMaxLength(20);

                entity.Property(x => x.Subject)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(x => x.Details)
                    .HasMaxLength(1000);

                entity.Property(x => x.ResolutionNote)
                    .HasMaxLength(500);

                entity.HasIndex(x => x.SyncId)
                    .IsUnique();

                entity.HasIndex(x => new { x.Type, x.Status });

                entity.HasOne(x => x.Customer)
                    .WithMany()
                    .HasForeignKey(x => x.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.LoggedBy)
                    .WithMany()
                    .HasForeignKey(x => x.LoggedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.ResolvedBy)
                    .WithMany()
                    .HasForeignKey(x => x.ResolvedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.ToTable(t =>
                {
                    // Rating is 1 to 5 when given
                    t.HasCheckConstraint("CK_CustomerInteractions_Rating",
                        "[Rating] IS NULL OR ([Rating] >= 1 AND [Rating] <= 5)");

                    // Inquiry: no sentiment, no rating. Feedback: sentiment required (Negative = complaint).
                    t.HasCheckConstraint("CK_CustomerInteractions_TypeShape",
                        "([Type] = 'Inquiry' AND [Sentiment] IS NULL AND [Rating] IS NULL) " +
                        "OR ([Type] = 'Feedback' AND [Sentiment] IS NOT NULL)");
                });
            });

            builder.Entity<RetainerTier>(entity =>
            {
                entity.HasKey(x => x.RetainerTierId);

                entity.Property(x => x.Name)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(x => x.MonthlyFee)
                    .HasPrecision(10, 2);

                entity.HasIndex(x => x.Name)
                    .IsUnique();

                entity.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_RetainerTiers_MonthlyFee", "[MonthlyFee] > 0");
                    t.HasCheckConstraint("CK_RetainerTiers_Videos", "[VideosPerMonth] > 0");
                });
            });

            builder.Entity<Promotion>(entity =>
            {
                entity.HasKey(x => x.PromotionId);

                // screen-only display field, filled in by the API
                entity.Ignore(x => x.TierName);

                entity.Property(x => x.Name)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(x => x.PercentOff)
                    .HasPrecision(5, 2);

                entity.Property(x => x.StartDate)
                    .HasColumnType("date");

                entity.Property(x => x.EndDate)
                    .HasColumnType("date");

                entity.HasOne(x => x.Tier)
                    .WithMany()
                    .HasForeignKey(x => x.RetainerTierId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Promotions_Percent", "[PercentOff] > 0 AND [PercentOff] <= 100");
                    t.HasCheckConstraint("CK_Promotions_Dates", "[EndDate] >= [StartDate]");
                });
            });

            builder.Entity<Retainer>(entity =>
            {
                entity.HasKey(x => x.RetainerId);

                // screen-only display fields, filled in by the API
                entity.Ignore(x => x.CustomerName);
                entity.Ignore(x => x.TierName);
                entity.Ignore(x => x.MonthlyFee);
                entity.Ignore(x => x.PromotionName);
                entity.Ignore(x => x.PercentOff);

                // Why the promotion was offered (the Business Intelligence basis, set by Open Retention)
                entity.Property(x => x.PromotionReason)
                    .HasMaxLength(300);

                entity.Property(x => x.Status)
                    .HasConversion<string>()
                    .HasMaxLength(20);

                entity.Property(x => x.StartDate)
                    .HasColumnType("date");

                entity.Property(x => x.EndDate)
                    .HasColumnType("date");

                entity.HasIndex(x => x.SyncId)
                    .IsUnique();

                entity.HasIndex(x => new { x.CustomerId, x.Status });

                entity.HasOne(x => x.Customer)
                    .WithMany()
                    .HasForeignKey(x => x.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Tier)
                    .WithMany()
                    .HasForeignKey(x => x.RetainerTierId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Promotion)
                    .WithMany()
                    .HasForeignKey(x => x.PromotionId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_Retainers_Dates", "[EndDate] IS NULL OR [EndDate] > [StartDate]"));
            });

            builder.Entity<Contract>(entity =>
            {
                entity.HasKey(x => x.ContractId);

                // screen-only display fields, filled in by the API
                entity.Ignore(x => x.CustomerName);

                entity.Property(x => x.Status)
                    .HasConversion<string>()
                    .HasMaxLength(20);

                entity.Property(x => x.SignedDate)
                    .HasColumnType("date");

                entity.Property(x => x.ExpiryDate)
                    .HasColumnType("date");

                entity.HasIndex(x => x.SyncId)
                    .IsUnique();

                // One row per version of a customer's contract
                entity.HasIndex(x => new { x.CustomerId, x.Version })
                    .IsUnique();

                entity.HasIndex(x => x.ExpiryDate);

                entity.HasOne(x => x.Customer)
                    .WithMany()
                    .HasForeignKey(x => x.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_Contracts_Dates", "[ExpiryDate] > [SignedDate]"));
            });

            builder.Entity<Payment>(entity =>
            {
                entity.HasKey(x => x.PaymentId);

                // screen-only display fields, filled in by the API
                entity.Ignore(x => x.CustomerId);
                entity.Ignore(x => x.CustomerName);
                entity.Ignore(x => x.TierName);
                entity.Ignore(x => x.RecordedByName);
                entity.Ignore(x => x.VoidRequested);
                entity.Ignore(x => x.VoidRequestedByName);
                entity.Ignore(x => x.VoidedByName);
                entity.Ignore(x => x.DaysOverdue);
                entity.Ignore(x => x.Stage);
                entity.Ignore(x => x.IsLapsePaused);

                entity.Property(x => x.Amount)
                    .HasPrecision(10, 2);

                entity.Property(x => x.ForMonth)
                    .HasColumnType("date");

                entity.Property(x => x.PaidDate)
                    .HasColumnType("date");

                entity.Property(x => x.Status)
                    .HasConversion<string>()
                    .HasMaxLength(20);

                entity.HasIndex(x => x.SyncId)
                    .IsUnique();

                entity.HasIndex(x => x.ForMonth);

                // One payment per retainer per month. A voided one doesn't count, so it can be recorded again.
                entity.HasIndex(x => new { x.RetainerId, x.ForMonth })
                    .IsUnique()
                    .HasFilter("[Status] <> 'Voided'");

                entity.HasOne(x => x.Retainer)
                    .WithMany()
                    .HasForeignKey(x => x.RetainerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.RecordedBy)
                    .WithMany()
                    .HasForeignKey(x => x.RecordedById)
                    .OnDelete(DeleteBehavior.Restrict);

                // Void approval: who asked, who voided, and why
                entity.Property(x => x.VoidReason).HasMaxLength(300);
                entity.Property(x => x.VoidRequestReason).HasMaxLength(300);

                entity.HasOne(x => x.VoidRequestedBy)
                    .WithMany()
                    .HasForeignKey(x => x.VoidRequestedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.VoidedBy)
                    .WithMany()
                    .HasForeignKey(x => x.VoidedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Payments_Amount", "[Amount] > 0");
                    t.HasCheckConstraint("CK_Payments_Month", "DATEPART(day, [ForMonth]) = 1");
                    t.HasCheckConstraint("CK_Payments_Status", "[Status] IN ('Paid', 'Voided')");
                });
            });

            builder.Entity<ContentRequest>(entity =>
            {
                entity.HasKey(x => x.ContentRequestId);

                // Display names the API fills in for the screen. Not columns.
                entity.Ignore(x => x.CustomerName);
                entity.Ignore(x => x.RequestedByName);
                entity.Ignore(x => x.ReviewedByName);

                entity.Property(x => x.Brief)
                    .HasMaxLength(1000)
                    .IsRequired();

                entity.Property(x => x.ReviewNote)
                    .HasMaxLength(500);

                entity.Property(x => x.DueDate)
                    .HasColumnType("date");

                entity.Property(x => x.Status)
                    .HasConversion<string>()
                    .HasMaxLength(20);

                entity.HasIndex(x => x.SyncId)
                    .IsUnique();

                entity.HasIndex(x => new { x.Status, x.CustomerId });

                entity.HasOne(x => x.Customer)
                    .WithMany()
                    .HasForeignKey(x => x.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.RequestedBy)
                    .WithMany()
                    .HasForeignKey(x => x.RequestedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.ReviewedBy)
                    .WithMany()
                    .HasForeignKey(x => x.ReviewedById)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Deliverable>(entity =>
            {
                entity.HasKey(x => x.DeliverableId);

                // Names and summaries the API fills in for the screen. Not columns.
                entity.Ignore(x => x.CustomerName);
                entity.Ignore(x => x.Brief);
                entity.Ignore(x => x.DueDate);
                entity.Ignore(x => x.VideographerName);
                entity.Ignore(x => x.EditorName);
                entity.Ignore(x => x.SocialMediaManagerName);
                entity.Ignore(x => x.Caption);
                entity.Ignore(x => x.ScheduledDate);

                entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
                entity.Property(x => x.Title).HasMaxLength(150);
                entity.Property(x => x.RawFootageLink).HasMaxLength(500);
                entity.Property(x => x.EditedVideoLink).HasMaxLength(500);
                entity.Property(x => x.ReviewNote).HasMaxLength(500);

                entity.HasIndex(x => x.SyncId).IsUnique();
                entity.HasIndex(x => x.Status);
                entity.HasIndex(x => x.ContentRequestId);
                entity.HasIndex(x => x.VideographerId);
                entity.HasIndex(x => x.EditorId);
                entity.HasIndex(x => x.SocialMediaManagerId);

                entity.HasOne(x => x.ContentRequest).WithMany().HasForeignKey(x => x.ContentRequestId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(x => x.Videographer).WithMany().HasForeignKey(x => x.VideographerId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(x => x.Editor).WithMany().HasForeignKey(x => x.EditorId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(x => x.SocialMediaManager).WithMany().HasForeignKey(x => x.SocialMediaManagerId).OnDelete(DeleteBehavior.Restrict);
            });

            // A deliverable is posted on one or more platforms, each with its own caption and posting time
            builder.Entity<DeliverablePlatform>(entity =>
            {
                entity.HasKey(x => x.DeliverablePlatformId);

                entity.Property(x => x.Platform).HasConversion<string>().HasMaxLength(20);
                entity.Property(x => x.Caption).HasMaxLength(1000);

                entity.HasIndex(x => x.SyncId).IsUnique();
                entity.HasIndex(x => new { x.DeliverableId, x.Platform }).IsUnique();

                entity.HasOne(x => x.Deliverable)
                    .WithMany(d => d.Platforms)
                    .HasForeignKey(x => x.DeliverableId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // The platforms a brief suggests
            builder.Entity<ContentRequestPlatform>(entity =>
            {
                entity.HasKey(x => x.ContentRequestPlatformId);

                entity.Property(x => x.Platform).HasConversion<string>().HasMaxLength(20);

                entity.HasIndex(x => x.SyncId).IsUnique();
                entity.HasIndex(x => new { x.ContentRequestId, x.Platform }).IsUnique();

                entity.HasOne(x => x.ContentRequest)
                    .WithMany(r => r.Platforms)
                    .HasForeignKey(x => x.ContentRequestId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<PaymentPolicy>(entity =>
            {
                entity.HasKey(x => x.PaymentPolicyId);

                entity.HasIndex(x => x.SyncId).IsUnique();

                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_PaymentPolicies_Days",
                    "[ReminderAfterDays] > 0 AND [ReminderAfterDays] < [PauseAfterDays] AND [PauseAfterDays] < [TerminateAfterDays]"));
            });

            builder.Entity<Notification>(entity =>
            {
                entity.HasKey(x => x.NotificationId);

                entity.Ignore(x => x.CustomerName);
                entity.Ignore(x => x.ResolvedByName);

                entity.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);
                entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
                entity.Property(x => x.Message).HasMaxLength(500).IsRequired();
                entity.Property(x => x.ForMonth).HasColumnType("date");

                entity.HasIndex(x => x.SyncId).IsUnique();
                entity.HasIndex(x => new { x.Status, x.IsRead });
                entity.HasIndex(x => new { x.RetainerId, x.ForMonth, x.Type });

                entity.HasOne(x => x.Customer).WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(x => x.Retainer).WithMany().HasForeignKey(x => x.RetainerId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(x => x.ResolvedBy).WithMany().HasForeignKey(x => x.ResolvedById).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(x => x.Recipient).WithMany().HasForeignKey(x => x.RecipientId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(x => x.Payment).WithMany().HasForeignKey(x => x.PaymentId).OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(x => new { x.RecipientId, x.Status, x.IsRead });
            });

            // Customer actions history (Open Retention): rows are only added
            builder.Entity<RetentionAction>(entity =>
            {
                entity.HasKey(x => x.RetentionActionId);

                // screen-only display fields, filled in by the API
                entity.Ignore(x => x.CustomerName);
                entity.Ignore(x => x.PerformedByName);

                entity.Property(x => x.ActionType).HasConversion<string>().HasMaxLength(20);
                entity.Property(x => x.PromotionName).HasMaxLength(100);
                entity.Property(x => x.PercentOff).HasPrecision(5, 2);
                entity.Property(x => x.Reason).HasMaxLength(300).IsRequired();

                entity.HasIndex(x => x.SyncId).IsUnique();
                entity.HasIndex(x => x.PerformedAt);
                entity.HasIndex(x => new { x.CustomerId, x.PerformedAt });

                entity.HasOne(x => x.Customer).WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(x => x.PerformedBy).WithMany().HasForeignKey(x => x.PerformedById).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<Retainer>().WithMany().HasForeignKey(x => x.RetainerId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<Promotion>().WithMany().HasForeignKey(x => x.PromotionId).OnDelete(DeleteBehavior.Restrict);
            });

            // Report export history: a report saved as a PDF, by whom and when. Rows are only added.
            builder.Entity<ReportExport>(entity =>
            {
                entity.HasKey(x => x.ReportExportId);

                // screen-only display field, filled in by the API
                entity.Ignore(x => x.ExportedByName);

                entity.Property(x => x.Kind).HasMaxLength(20).IsRequired();
                entity.Property(x => x.Title).HasMaxLength(100).IsRequired();
                entity.Property(x => x.DateFrom).HasColumnType("date");
                entity.Property(x => x.DateTo).HasColumnType("date");
                entity.Property(x => x.FileName).HasMaxLength(200).IsRequired();
                entity.Property(x => x.FilePath).HasMaxLength(500);

                entity.HasIndex(x => x.SyncId).IsUnique();
                entity.HasIndex(x => x.ExportedAt);
                entity.HasIndex(x => new { x.ExportedById, x.ExportedAt });

                entity.HasOne(x => x.ExportedBy).WithMany().HasForeignKey(x => x.ExportedById).OnDelete(DeleteBehavior.Restrict);
            });

            // Emails about overdue payments (reminders, paused and terminated notices): every attempt, sent or not. Rows are only added.
            builder.Entity<PaymentReminder>(entity =>
            {
                entity.HasKey(x => x.PaymentReminderId);

                // screen-only display field, filled in by the API
                entity.Ignore(x => x.SentByName);

                entity.Property(x => x.Stage).HasConversion<string>().HasMaxLength(20);
                entity.Property(x => x.ForMonth).HasColumnType("date");
                entity.Property(x => x.SentToEmail).HasMaxLength(150);
                entity.Property(x => x.Error).HasMaxLength(300);

                entity.HasIndex(x => x.SyncId).IsUnique();
                entity.HasIndex(x => x.SentAt);
                entity.HasIndex(x => new { x.RetainerId, x.ForMonth, x.Stage });

                entity.HasOne<Retainer>().WithMany().HasForeignKey(x => x.RetainerId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<Customer>().WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(x => x.SentBy).WithMany().HasForeignKey(x => x.SentById).OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<SyncTombstone>(entity =>
            {
                entity.HasKey(x => x.TombstoneId);
                entity.Property(x => x.TableName).HasMaxLength(128).IsRequired();
                entity.HasIndex(x => new { x.TableName, x.RowSyncId });
            });
        }
    }
}