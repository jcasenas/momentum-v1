using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;   // add: for TenantCrmDbContext
using System;
using System.Collections.Generic;
using System.Linq;

namespace MomentumCRM.api.seeding       // was MomentumCRM.infrastructure.data
{
    public static class TenantBSeeder
    {
        private static readonly Platform[] SeedPlatforms = { Platform.TikTok, Platform.Instagram, Platform.Facebook, Platform.YouTube };

        private static readonly string[] Topics =
        {
            "Behind the scenes", "Product spotlight", "Day in the life", "Tips and tricks", "Q&A session", "Trend remix",
            "Before and after", "Weekly recap", "Unboxing", "Story time", "Challenge", "Myth busting"
        };

        // One row per customer to create. Tier "" = no retainer (a Prospect).
        private class Plan
        {
            public string Name = "";
            public ContentType Type;
            public CustomerStatus Status;
            public string Tier = "";
            public DateTime Start;
            public int ContractMonths = 12;
            public bool Renewed;            // an old Expired contract plus a new Active one
            public bool Promo;              // the retainer uses the promotion
            public bool VoidDemo;           // one payment that was voided and recorded again
            public DateTime? FirstUnpaid;   // a late payer: this month and every month after is not paid
        }

        public static string Run(TenantCrmDbContext ctx)
        {
            if (ctx.Customers.Any())
                throw new InvalidOperationException("Tenant B already has customers, so nothing was seeded.");

            var admin = ActiveStaff(ctx, Role.Admin)[0];
            var managers = ActiveStaff(ctx, Role.Manager);
            var videographers = ActiveStaff(ctx, Role.Staff, StaffType.Videographer);
            var editors = ActiveStaff(ctx, Role.Staff, StaffType.Editor);
            var socials = ActiveStaff(ctx, Role.Staff, StaffType.SocialMediaManager);

            var recorders = new List<Employee> { admin };
            recorders.AddRange(managers);

            var rnd = new Random(2026);   // same seed = same data every time
            DateTime now = DateTime.UtcNow;
            DateTime today = now.Date;
            DateTime thisMonth = new DateTime(today.Year, today.Month, 1);

            using var tx = ctx.Database.BeginTransaction();

            // ---------- the customers to create ----------
            var plans = new List<Plan>
            {
                new Plan { Name = "Mika Villanueva",  Type = ContentType.Beauty,        Status = CustomerStatus.Active,   Tier = "Growth",  Start = new DateTime(2026, 1, 5),  Renewed = true },
                new Plan { Name = "Carlo Dela Cruz",  Type = ContentType.Fitness,       Status = CustomerStatus.Active,   Tier = "Starter", Start = new DateTime(2026, 6, 3),  VoidDemo = true },
                new Plan { Name = "Bea Navarro",      Type = ContentType.Lifestyle,     Status = CustomerStatus.Active,   Tier = "Growth",  Start = new DateTime(2026, 6, 28), ContractMonths = 6 },
                new Plan { Name = "Joaquin Reyes",    Type = ContentType.Finance,       Status = CustomerStatus.Active,   Tier = "Starter", Start = new DateTime(2026, 7, 10), ContractMonths = 6 },
                new Plan { Name = "Trisha Ocampo",    Type = ContentType.Food,          Status = CustomerStatus.Active,   Tier = "Scale",   Start = new DateTime(2026, 7, 15), Promo = true },
                new Plan { Name = "Paolo Santiago",   Type = ContentType.Gaming,        Status = CustomerStatus.Active,   Tier = "Growth",  Start = new DateTime(2026, 8, 1),  FirstUnpaid = new DateTime(2026, 10, 1) },
                new Plan { Name = "Hana Cortez",      Type = ContentType.Fashion,       Status = CustomerStatus.Active,   Tier = "Starter", Start = new DateTime(2026, 8, 20), FirstUnpaid = new DateTime(2026, 11, 1) },
                new Plan { Name = "Lia Fernandez",    Type = ContentType.Travel,        Status = CustomerStatus.Active,   Tier = "Growth",  Start = new DateTime(2026, 9, 5) },
                new Plan { Name = "Marco Tan",        Type = ContentType.Tech,          Status = CustomerStatus.Active,   Tier = "Scale",   Start = new DateTime(2026, 10, 1), Promo = true },
                new Plan { Name = "Nina Bautista",    Type = ContentType.Education,     Status = CustomerStatus.Paused,   Tier = "Starter", Start = new DateTime(2026, 6, 15) },
                new Plan { Name = "Rafael Castillo",  Type = ContentType.Entertainment, Status = CustomerStatus.Churned,  Tier = "Starter", Start = new DateTime(2026, 6, 1),  ContractMonths = 6 },
                new Plan { Name = "Sofia Mercado",    Type = ContentType.Beauty,        Status = CustomerStatus.Prospect, Start = new DateTime(2026, 12, 1) },
                new Plan { Name = "Dante Villareal",  Type = ContentType.Gaming,        Status = CustomerStatus.Prospect, Start = new DateTime(2026, 12, 5) },
            };

            // ---------- tiers and the promotion (reuses them if they already exist) ----------
            var tiers = new Dictionary<string, RetainerTier>();
            foreach (var (name, fee, videos) in new[] { ("Starter", 8000m, 4), ("Growth", 15000m, 8), ("Scale", 28000m, 16) })
            {
                var tier = ctx.RetainerTiers.FirstOrDefault(t => t.Name == name)
                    ?? new RetainerTier { Name = name, MonthlyFee = fee, VideosPerMonth = videos };
                if (tier.RetainerTierId == 0) ctx.RetainerTiers.Add(tier);
                tiers[name] = tier;
            }

            var promo = ctx.Promotions.FirstOrDefault(p => p.Name == "Holiday Promo")
                ?? new Promotion { Name = "Holiday Promo", PercentOff = 10, StartDate = new DateTime(2026, 8, 1), EndDate = new DateTime(2026, 12, 31) };
            if (promo.PromotionId == 0) ctx.Promotions.Add(promo);
            ctx.SaveChanges();

            // ---------- customers ----------
            var customers = new List<Customer>();
            for (int i = 0; i < plans.Count; i++)
            {
                var p = plans[i];
                customers.Add(new Customer
                {
                    Name = p.Name,
                    Email = p.Name.Replace(" ", "").ToLower() + "@example.com",
                    MobileNumber = "+63 9" + rnd.Next(10, 100) + " " + rnd.Next(100, 1000) + " " + rnd.Next(1000, 10000),
                    ContentType = p.Type,
                    Status = p.Status,
                    ManagerId = p.Status == CustomerStatus.Prospect ? (int?)null : Pick(managers, i).EmployeeId,
                    DateAdded = p.Start.AddDays(-7)
                });
            }
            ctx.Customers.AddRange(customers);
            ctx.SaveChanges();

            // ---------- contracts and retainers ----------
            var retainers = new List<(Retainer Retainer, Plan Plan, RetainerTier Tier)>();
            for (int i = 0; i < plans.Count; i++)
            {
                var p = plans[i];
                if (p.Tier == "") continue;

                var c = customers[i];
                var tier = tiers[p.Tier];

                if (p.Renewed)
                {
                    ctx.Contracts.Add(new Contract { CustomerId = c.CustomerId, Version = 1, SignedDate = p.Start, ExpiryDate = p.Start.AddMonths(6), Status = ContractStatus.Expired });
                    ctx.Contracts.Add(new Contract { CustomerId = c.CustomerId, Version = 2, SignedDate = p.Start.AddMonths(6), ExpiryDate = p.Start.AddMonths(18), Status = ContractStatus.Active });
                }
                else
                {
                    ctx.Contracts.Add(new Contract
                    {
                        CustomerId = c.CustomerId,
                        Version = 1,
                        SignedDate = p.Start,
                        ExpiryDate = p.Start.AddMonths(p.ContractMonths),
                        Status = p.Status == CustomerStatus.Churned ? ContractStatus.Terminated : ContractStatus.Active
                    });
                }

                var retainer = new Retainer
                {
                    CustomerId = c.CustomerId,
                    RetainerTierId = tier.RetainerTierId,
                    PromotionId = p.Promo ? promo.PromotionId : (int?)null,
                    StartDate = p.Start,
                    EndDate = p.Status == CustomerStatus.Churned ? new DateTime(2026, 9, 30) : (DateTime?)null,
                    Status = p.Status == CustomerStatus.Active ? RetainerStatus.Active
                           : p.Status == CustomerStatus.Paused ? RetainerStatus.Paused
                           : RetainerStatus.Cancelled
                };
                ctx.Retainers.Add(retainer);
                retainers.Add((retainer, p, tier));
            }
            ctx.SaveChanges();

            // ---------- payments: one per retainer per month, with a few gaps and one void ----------
            var payments = new List<Payment>();
            foreach (var (retainer, p, tier) in retainers)
            {
                DateTime last = p.Status == CustomerStatus.Churned ? new DateTime(2026, 9, 1)
                              : p.Status == CustomerStatus.Paused ? new DateTime(2026, 8, 1)
                              : thisMonth;

                for (DateTime m = new DateTime(p.Start.Year, p.Start.Month, 1); m <= last; m = m.AddMonths(1))
                {
                    if (p.FirstUnpaid != null && m >= p.FirstUnpaid.Value) break;          // late payer
                    if (m == thisMonth && rnd.NextDouble() < 0.35) continue;               // this month not paid yet

                    decimal due = Due(tier, p.Promo ? promo : null, m);
                    DateTime paid = m.AddDays(rnd.Next(0, 10));
                    if (paid > today) paid = today;
                    var recorder = Pick(recorders, payments.Count);

                    if (p.VoidDemo && m == new DateTime(2026, 8, 1))
                    {
                        // a wrong amount: a Manager asked, the Admin voided it, then it was recorded again below
                        payments.Add(new Payment
                        {
                            RetainerId = retainer.RetainerId,
                            ForMonth = m,
                            Amount = due + 1000,
                            PaidDate = paid,
                            RecordedById = recorder.EmployeeId,
                            Status = PaymentStatus.Voided,
                            VoidRequestedById = managers[0].EmployeeId,
                            VoidRequestedAt = paid.AddDays(1),
                            VoidRequestReason = "Wrong amount was entered.",
                            VoidedById = admin.EmployeeId,
                            VoidedAt = paid.AddDays(2),
                            VoidReason = "Wrong amount was entered."
                        });
                    }

                    payments.Add(new Payment
                    {
                        RetainerId = retainer.RetainerId,
                        ForMonth = m,
                        Amount = due,
                        PaidDate = paid,
                        RecordedById = recorder.EmployeeId,
                        Status = PaymentStatus.Paid
                    });
                }
            }
            ctx.Payments.AddRange(payments);
            ctx.SaveChanges();

            // ---------- production: content requests, then a deliverable for each approved one ----------
            var requests = new List<ContentRequest>();
            var deliverables = new List<Deliverable>();
            int serial = 0;

            ContentRequest MakeRequest(Customer c, DateTime created, ContentRequestStatus status, string topic)
            {
                var r = new ContentRequest
                {
                    CustomerId = c.CustomerId,
                    RequestedById = c.ManagerId!.Value,
                    Brief = "Film a short " + topic.ToLower() + " video for " + c.Name + ". Keep it on brand, 30 to 45 seconds, with a strong hook in the first three seconds.",
                    DueDate = created.Date.AddDays(rnd.Next(7, 15)),
                    Status = status,
                    CreatedAt = created
                };

                if (status == ContentRequestStatus.Approved || status == ContentRequestStatus.Rejected)
                {
                    r.ReviewedById = admin.EmployeeId;
                    r.ReviewedAt = created.AddHours(4);
                }
                if (status == ContentRequestStatus.Rejected)
                    r.ReviewNote = "The brief is too broad. Narrow it down to one idea.";

                foreach (var pl in SeedPlatforms.OrderBy(x => rnd.Next()).Take(rnd.Next(1, 4)))
                    r.Platforms.Add(new ContentRequestPlatform { Platform = pl });

                requests.Add(r);
                return r;
            }

            void MakeDeliverable(ContentRequest r, Customer c, string topic)
            {
                // the older the request, the further along it is (DeliverableStatus goes Assigned = 0 ... Scheduled = 6)
                int age = (int)(now - r.CreatedAt).TotalDays;
                int step = Math.Clamp(age / 6 + rnd.Next(-1, 2), 0, 6);
                serial++;

                var d = new Deliverable
                {
                    ContentRequest = r,
                    Title = c.Name + " - " + topic,
                    VideographerId = Pick(videographers, serial).EmployeeId,
                    EditorId = Pick(editors, serial).EmployeeId,
                    SocialMediaManagerId = Pick(socials, serial).EmployeeId,
                    Status = (DeliverableStatus)step,
                    CreatedAt = r.ReviewedAt!.Value.AddHours(1)
                };

                if (step >= 1) d.RawFootageLink = "https://drive.google.com/drive/folders/b-raw-" + serial;
                if (step >= 3) d.EditedVideoLink = "https://drive.google.com/drive/folders/b-edit-" + serial;
                if (step == 2 && rnd.Next(3) == 0) d.ReviewNote = "Trim the intro and fix the audio levels.";

                foreach (var rp in r.Platforms)
                {
                    var dp = new DeliverablePlatform { Platform = rp.Platform };
                    if (step >= 5)   // caption and posting time exist from CaptionReview onward
                    {
                        dp.Caption = topic + " with " + c.Name + " is here. Save this for later and tag a friend.";
                        dp.PostAt = r.CreatedAt.Date.AddDays(rnd.Next(7, 13)).AddHours(rnd.Next(2) == 0 ? 10 : 18);
                    }
                    d.Platforms.Add(dp);
                }
                deliverables.Add(d);
            }

            var activeIndexes = new List<int>();
            for (int i = 0; i < plans.Count; i++)
            {
                if (plans[i].Status != CustomerStatus.Active) continue;
                activeIndexes.Add(i);

                var c = customers[i];
                var tier = tiers[plans[i].Tier];

                // the last 12 weeks only, about half of the tier's videos per month (at most 8)
                DateTime windowStart = plans[i].Start > today.AddDays(-84) ? plans[i].Start : today.AddDays(-84);
                double span = (today.AddDays(-2) - windowStart).TotalDays;
                int months = Math.Max(1, (int)((today - windowStart).TotalDays / 30));
                int count = Math.Min(8, months * tier.VideosPerMonth / 2);

                for (int k = 0; k < count; k++)
                {
                    string topic = Topics[rnd.Next(Topics.Length)];
                    var r = MakeRequest(c, windowStart.AddDays(rnd.NextDouble() * span), ContentRequestStatus.Approved, topic);
                    MakeDeliverable(r, c, topic);
                }
            }

            // requests that never became deliverables
            var others = new[]
            {
                ContentRequestStatus.Pending, ContentRequestStatus.Pending, ContentRequestStatus.Pending, ContentRequestStatus.Pending,
                ContentRequestStatus.Rejected, ContentRequestStatus.Rejected, ContentRequestStatus.Cancelled
            };
            for (int e = 0; e < others.Length; e++)
            {
                var c = customers[activeIndexes[e % activeIndexes.Count]];
                int daysAgo = others[e] == ContentRequestStatus.Pending ? rnd.Next(1, 6) : rnd.Next(3, 20);
                MakeRequest(c, today.AddDays(-daysAgo).AddHours(rnd.Next(8, 17)), others[e], Topics[rnd.Next(Topics.Length)]);
            }

            ctx.ContentRequests.AddRange(requests);
            ctx.Deliverables.AddRange(deliverables);
            ctx.SaveChanges();

            tx.Commit();

            return "Seeded " + customers.Count + " customers, " + retainers.Count + " retainers, " + payments.Count + " payments, "
                 + requests.Count + " content requests and " + deliverables.Count + " deliverables.";
        }

        // Active employees of a role (and staff type). Fails with a clear message when there is none.
        private static List<Employee> ActiveStaff(TenantCrmDbContext ctx, Role role, StaffType? type = null)
        {
            var list = ctx.Employees
                .Where(e => e.IsActive && e.Role == role && (type == null || e.StaffType == type))
                .OrderBy(e => e.EmployeeId)
                .ToList();

            if (list.Count == 0)
                throw new InvalidOperationException("Tenant B has no active " + (type != null ? type.ToString() : role.ToString())
                    + ". Add one on the Users screen first.");

            return list;
        }

        // Round robin, so the work is shared between the people of that role
        private static T Pick<T>(List<T> list, int i)
        {
            return list[i % list.Count];
        }

        // Tier fee minus the promotion, if the month falls inside it
        private static decimal Due(RetainerTier tier, Promotion? promo, DateTime month)
        {
            decimal fee = tier.MonthlyFee;
            if (promo != null && month >= promo.StartDate && month <= promo.EndDate)
                fee -= fee * promo.PercentOff / 100m;
            return Math.Round(fee, 2);
        }
    }
}