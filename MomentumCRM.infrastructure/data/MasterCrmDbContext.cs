using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.entities;
using MomentumCRM.infrastructure.sync;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MomentumCRM.infrastructure.data
{
    public class MasterCrmDbContext : IdentityDbContext
    {
        public DbSet<Company> Companies => Set<Company>();

        public DbSet<CompanyDatabase> CompanyDatabases => Set<CompanyDatabase>();

        public DbSet<UserCompany> UserCompanies => Set<UserCompany>();

        public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();

        public DbSet<CompanySubscription> CompanySubscriptions => Set<CompanySubscription>();

        public DbSet<SubscriptionRequest> SubscriptionRequests => Set<SubscriptionRequest>();

        public DbSet<TermsVersion> TermsVersions => Set<TermsVersion>();

        public DbSet<TermsAcceptance> TermsAcceptances => Set<TermsAcceptance>();

        public DbSet<SyncTombstone> SyncTombstones => Set<SyncTombstone>();

        public MasterCrmDbContext(DbContextOptions<MasterCrmDbContext> options) : base(options) { }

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

            builder.Entity<Company>(entity =>
            {
                entity.HasKey(x => x.CompanyId);

                entity.Ignore(x => x.ServerName);
                entity.Ignore(x => x.DatabaseName);
                entity.Ignore(x => x.PlanName);
                entity.Ignore(x => x.MaxUsers);
                entity.Ignore(x => x.MaxBranches);
                entity.Ignore(x => x.SubscriptionStatus);
                entity.Ignore(x => x.SubscriptionEnd);
                entity.Ignore(x => x.UsersUsed);
                entity.Ignore(x => x.BranchesUsed);
                entity.Ignore(x => x.ConnectionString);
                entity.Ignore(x => x.PlanId);
                entity.Ignore(x => x.AdminFullName);
                entity.Ignore(x => x.AdminPassword);

                entity.Property(x => x.CompanyCode)
                .HasMaxLength(50)
                .IsRequired();

                entity.Property(x => x.CompanyName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(x => x.Country)
                    .HasMaxLength(2)
                    .IsRequired()
                    .HasDefaultValue("PH");

                entity.HasIndex(x => x.CompanyCode)
                    .IsUnique();
            });

            builder.Entity<CompanyDatabase>(entity =>
            {
                entity.HasKey(x => x.CompanyDatabaseId);

                entity.Ignore(x => x.AgencyCode);
                entity.Ignore(x => x.AgencyName);
                entity.Ignore(x => x.Source);
                entity.Ignore(x => x.ConnectionString);
                entity.Ignore(x => x.IsConnected);
                entity.Ignore(x => x.Message);

                entity.Property(x => x.ServerName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(x => x.DatabaseName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.HasOne(x => x.Company)
                    .WithMany()
                    .HasForeignKey(x => x.CompanyId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Which company an Identity user belongs to (one company per user)
            builder.Entity<UserCompany>(entity =>
            {
                entity.HasKey(x => x.UserCompanyId);

                entity.Property(x => x.IdentityUserId)
                    .HasMaxLength(450)
                    .IsRequired();

                entity.HasIndex(x => x.IdentityUserId)
                    .IsUnique();

                entity.HasOne(x => x.Company)
                    .WithMany()
                    .HasForeignKey(x => x.CompanyId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<IdentityUser>()
                    .WithMany()
                    .HasForeignKey(x => x.IdentityUserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<SubscriptionPlan>(entity =>
            {
                entity.HasKey(x => x.SubscriptionPlanId);

                entity.Ignore(x => x.AgenciesUsing);

                entity.Property(x => x.Name)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(x => x.MonthlyFee)
                    .HasPrecision(10, 2);

                entity.HasIndex(x => x.Name)
                    .IsUnique();

                entity.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_SubscriptionPlans_MaxUsers", "[MaxUsers] > 0");
                    t.HasCheckConstraint("CK_SubscriptionPlans_MaxBranches", "[MaxBranches] >= 0");
                });
            });

            builder.Entity<CompanySubscription>(entity =>
            {
                entity.HasKey(x => x.CompanySubscriptionId);

                entity.Ignore(x => x.AgencyName);
                entity.Ignore(x => x.AgencyCode);
                entity.Ignore(x => x.PlanName);
                entity.Ignore(x => x.MonthlyFee);
                entity.Ignore(x => x.MaxUsers);
                entity.Ignore(x => x.MaxBranches);
                entity.Ignore(x => x.IsCurrent);
                entity.Ignore(x => x.DaysLeft);
                entity.Ignore(x => x.UsersUsed);
                entity.Ignore(x => x.BranchesUsed);

                entity.Property(x => x.Status)
                    .HasConversion<string>()
                    .HasMaxLength(20);

                entity.Property(x => x.StartDate)
                    .HasColumnType("date");

                entity.Property(x => x.EndDate)
                    .HasColumnType("date");

                entity.HasIndex(x => new { x.CompanyId, x.Status });

                entity.HasOne(x => x.Company)
                    .WithMany()
                    .HasForeignKey(x => x.CompanyId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Plan)
                    .WithMany()
                    .HasForeignKey(x => x.SubscriptionPlanId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_CompanySubscriptions_Dates", "[EndDate] > [StartDate]"));
            });

            builder.Entity<SubscriptionRequest>(entity =>
            {
                entity.HasKey(x => x.SubscriptionRequestId);

                entity.Ignore(x => x.AgencyName);
                entity.Ignore(x => x.AgencyCode);
                entity.Ignore(x => x.CurrentPlanName);
                entity.Ignore(x => x.RequestedPlanName);
                entity.Ignore(x => x.PeriodEnd);

                entity.Property(x => x.Type)
                    .HasConversion<string>()
                    .HasMaxLength(20);

                entity.Property(x => x.Status)
                    .HasConversion<string>()
                    .HasMaxLength(20);

                entity.Property(x => x.Reason).HasMaxLength(500);
                entity.Property(x => x.DecisionNote).HasMaxLength(500);
                entity.Property(x => x.DecidedBy).HasMaxLength(100);
                entity.Property(x => x.RequestedBy).HasMaxLength(100).IsRequired();

                entity.HasIndex(x => new { x.CompanyId, x.Status });

                entity.HasOne(x => x.Company)
                    .WithMany()
                    .HasForeignKey(x => x.CompanyId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Subscription)
                    .WithMany()
                    .HasForeignKey(x => x.CompanySubscriptionId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.CurrentPlan)
                    .WithMany()
                    .HasForeignKey(x => x.CurrentPlanId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.RequestedPlan)
                    .WithMany()
                    .HasForeignKey(x => x.RequestedPlanId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<TermsVersion>(entity =>
            {
                entity.HasKey(x => x.TermsVersionId);

                entity.Ignore(x => x.AcceptedCount);
                entity.Ignore(x => x.AcceptedByMe);

                entity.Property(x => x.Title)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(x => x.Body)
                    .IsRequired();

                entity.HasIndex(x => x.Version)
                    .IsUnique();
            });

            builder.Entity<TermsAcceptance>(entity =>
            {
                entity.HasKey(x => x.TermsAcceptanceId);

                entity.Ignore(x => x.EmployeeId);
                entity.Ignore(x => x.FullName);
                entity.Ignore(x => x.Username);
                entity.Ignore(x => x.Role);
                entity.Ignore(x => x.AcceptedVersion);

                entity.Property(x => x.IdentityUserId)
                    .HasMaxLength(450)
                    .IsRequired();

                // A user accepts each version once
                entity.HasIndex(x => new { x.IdentityUserId, x.TermsVersionId })
                    .IsUnique();

                entity.HasOne(x => x.TermsVersion)
                    .WithMany()
                    .HasForeignKey(x => x.TermsVersionId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<IdentityUser>()
                    .WithMany()
                    .HasForeignKey(x => x.IdentityUserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Master tables that sync. SyncId / UpdatedAt / IsSynced are shadow columns, so the entity classes stay as they are.
            foreach (var type in new[]
            {
                typeof(Company), typeof(CompanyDatabase), typeof(UserCompany), typeof(SubscriptionPlan),
                typeof(CompanySubscription), typeof(SubscriptionRequest), typeof(TermsVersion), typeof(TermsAcceptance), typeof(IdentityUser)
            })
            {
                builder.Entity(type).Property<Guid>("SyncId").HasDefaultValueSql("NEWID()");
                builder.Entity(type).Property<DateTime>("UpdatedAt").HasDefaultValueSql("SYSUTCDATETIME()");
                builder.Entity(type).Property<bool>("IsSynced").HasDefaultValue(false);
                builder.Entity(type).HasIndex("SyncId").IsUnique();
            }

            builder.Entity<SyncTombstone>(entity =>
            {
                entity.HasKey(x => x.TombstoneId);
                entity.Property(x => x.TableName).HasMaxLength(128).IsRequired();
                entity.HasIndex(x => new { x.TableName, x.RowSyncId });
            });
        }
    }
}