using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.seeding
{
    // Optional sample data for Tenant C's production workflow, so the Dashboard charts (Content Output Volume, Platform Distribution,
    // Workflow Bottlenecks) and My Tasks / Production have something to show. Run it AFTER TenantCSampleDataSeeder: the requests
    // are made for those sample customers (emails ending in @sample.momentum.test).
    //  - 55 approved content requests with 100 deliverables, created over the last 12 weeks (relative to the day it runs)
    //  - each deliverable is posted on one to three platforms (the brief suggests the platforms its videos use), with a shared
    //    caption or one per platform, and the same posting time or different ones
    //  - 6 pending, 4 rejected and 2 cancelled requests, so the request screens and the Pending Approvals card are not empty
    //  - deliverables sit at every production step, with most waiting in editing and filming (the bottleneck)
    //  - only ADDS rows; if any request already exists for a sample customer it does nothing (safe to run twice)
    //  - reset = true (Seed:ResetProduction) first deletes the earlier sample production data, so it can be seeded again:
    //    every content request of a sample customer, with its deliverables and platforms. Nothing of other customers is touched.
    //  - existing staff are reused: needs at least one active Videographer, Editor and Social Media Manager
    public static class TenantCProductionSampleSeeder
    {
        private const string Marker = "@sample.momentum.test";

        private static readonly Dictionary<ContentType, string[]> Topics = new()
        {
            [ContentType.Lifestyle] = new[] { "Morning routine reset", "Weekend apartment tour", "What I eat in a day" },
            [ContentType.Fashion] = new[] { "Thrift haul and styling", "Five outfits one blazer", "Seasonal lookbook" },
            [ContentType.Beauty] = new[] { "Skincare routine for oily skin", "Five-minute makeup", "Drugstore dupes review" },
            [ContentType.Finance] = new[] { "How to start an emergency fund", "Budgeting on a fresh graduate salary", "Index funds explained" },
            [ContentType.Food] = new[] { "Street food crawl", "Budget meal prep", "Three-ingredient desserts" },
            [ContentType.Travel] = new[] { "Weekend in Siargao", "Hidden cafes of Davao", "Packing light for a week" },
            [ContentType.Fitness] = new[] { "Home workout, no equipment", "Beginner leg day", "Thirty-day mobility challenge" },
            [ContentType.Tech] = new[] { "Budget phone camera test", "Desk setup tour", "Five apps that save time" },
            [ContentType.Gaming] = new[] { "Ranked climb highlights", "New patch first impressions", "Funniest fails of the week" },
            [ContentType.Entertainment] = new[] { "Skit: the group chat", "Reacting to fan edits", "Behind the scenes bloopers" },
            [ContentType.Education] = new[] { "Study with me session", "Three note-taking methods", "Explaining a hard topic in one minute" },
            [ContentType.Other] = new[] { "Day in my life", "Q and A with followers", "Collab announcement" }
        };

        private static readonly string[] VideoNotes =
        {
            "The colors look flat, please regrade the intro.",
            "Audio is too quiet in the middle section, please fix.",
            "Cut the first five seconds, the hook should start sooner.",
            "Subtitles are out of sync after the second scene."
        };

        private static readonly string[] CaptionNotes =
        {
            "A caption is too long for its platform, please shorten it.",
            "Please add the brand hashtag and the call to action."
        };

        // A hashtag line that differs by platform, for the deliverables with one caption each
        private static string PlatformTag(Platform p)
        {
            switch (p)
            {
                case Platform.TikTok: return "#fyp #momentum";
                case Platform.Instagram: return "Link in bio. #reels #momentum";
                case Platform.Facebook: return "Share with a friend who needs this. #momentum";
                case Platform.YouTube: return "Subscribe for more. #shorts #momentum";
                default: return "#momentum";
            }
        }

        private static DateTime StartOfWeek(DateTime d) => d.Date.AddDays(-(((int)d.DayOfWeek + 6) % 7));

        public static async Task SeedTenantCProductionAsync(IServiceProvider services, ILogger logger, bool reset = false)
        {
            try
            {
                using var scope = services.CreateScope();
                var master = scope.ServiceProvider.GetRequiredService<MasterCrmDbContext>();
                var tenants = scope.ServiceProvider.GetRequiredService<TenantDbContextFactory>();

                var db = await master.CompanyDatabases
                    .AsNoTracking()
                    .Include(d => d.Company)
                    .FirstOrDefaultAsync(d => d.IsActive && d.Company != null && d.Company.CompanyCode == "C");
                if (db == null)
                {
                    logger.LogWarning("Production sample data: Tenant C was not found.");
                    return;
                }

                using var ctx = tenants.Create("C", db.ServerName, db.DatabaseName);

                var sample = await ctx.Customers
                    .Where(c => c.Email != null && c.Email.EndsWith(Marker))
                    .ToListAsync();
                if (sample.Count == 0)
                {
                    logger.LogWarning("Production sample data: add the Tenant C sample customers first (Seed:SampleData).");
                    return;
                }

                var sampleIds = sample.Select(c => c.CustomerId).ToList();

                if (reset)
                {
                    await using var wipe = await ctx.Database.BeginTransactionAsync();
                    // platforms go with their deliverable or request (cascade); the deliverables must go before their requests
                    var oldDeliverables = await ctx.Deliverables
                        .Where(d => d.ContentRequest != null && sampleIds.Contains(d.ContentRequest.CustomerId)).ToListAsync();
                    ctx.Deliverables.RemoveRange(oldDeliverables);
                    await ctx.SaveChangesAsync();

                    var oldRequests = await ctx.ContentRequests.Where(r => sampleIds.Contains(r.CustomerId)).ToListAsync();
                    ctx.ContentRequests.RemoveRange(oldRequests);
                    await ctx.SaveChangesAsync();
                    await wipe.CommitAsync();
                    logger.LogInformation("Production sample data: removed {Requests} requests and {Deliverables} deliverables of the sample customers.",
                        oldRequests.Count, oldDeliverables.Count);
                }
                if (await ctx.ContentRequests.AnyAsync(r => sampleIds.Contains(r.CustomerId)))
                {
                    logger.LogInformation("Production sample data: already added to Tenant C, skipping.");
                    return;
                }

                var employees = await ctx.Employees.Where(e => e.IsActive).OrderBy(e => e.EmployeeId).ToListAsync();
                var admin = employees.FirstOrDefault(e => e.Role == Role.Admin);
                var videographers = employees.Where(e => e.Role == Role.Staff && e.StaffType == StaffType.Videographer).ToList();
                var editors = employees.Where(e => e.Role == Role.Staff && e.StaffType == StaffType.Editor).ToList();
                var managers = employees.Where(e => e.Role == Role.Staff && e.StaffType == StaffType.SocialMediaManager).ToList();
                if (admin == null || videographers.Count == 0 || editors.Count == 0 || managers.Count == 0)
                {
                    logger.LogWarning("Production sample data: Tenant C needs an admin and at least one videographer, editor and social media manager.");
                    return;
                }

                var rnd = new Random(1201);
                DateTime now = DateTime.Now;
                DateTime today = now.Date;
                DateTime thisWeek = StartOfWeek(today);

                // How much each customer asks for follows their tier: Scale the most, Starter the least
                var tierByCustomer = await ctx.Retainers
                    .Where(r => sampleIds.Contains(r.CustomerId))
                    .Select(r => new { r.CustomerId, Tier = r.Tier!.Name })
                    .ToDictionaryAsync(x => x.CustomerId, x => x.Tier);
                var active = sample.Where(c => c.Status == CustomerStatus.Active).ToList();
                var weighted = new List<Customer>();
                foreach (var c in active)
                {
                    int w = tierByCustomer.TryGetValue(c.CustomerId, out var tier) ? (tier == "Scale" ? 4 : tier == "Growth" ? 2 : 1) : 1;
                    for (int i = 0; i < w; i++) weighted.Add(c);
                }
                if (weighted.Count == 0)
                {
                    logger.LogWarning("Production sample data: no Active sample customers.");
                    return;
                }

                // ---------- 100 creation times: more in some weeks than others, newest week only part-way ----------
                int[] weekWeights = { 5, 10, 9, 12, 8, 11, 9, 7, 6, 6, 4, 3 };   // this week, last week, ... 12 weeks back
                var dates = new List<DateTime>();
                while (dates.Count < 100)
                {
                    int pick = rnd.Next(weekWeights.Sum()), week = 0;
                    while (pick >= weekWeights[week]) { pick -= weekWeights[week]; week++; }

                    DateTime d = thisWeek.AddDays(-7 * week + rnd.Next(0, 7)).AddHours(rnd.Next(8, 19)).AddMinutes(rnd.Next(0, 60));
                    if (d > now) d = now.AddHours(-rnd.Next(1, 20));
                    dates.Add(d);
                }
                dates.Sort();

                // ---------- 55 approved requests, each with one to three deliverables ----------
                var sizes = Enumerable.Repeat(1, 55).ToArray();
                for (int extra = 45; extra > 0;)
                {
                    int i = rnd.Next(55);
                    if (sizes[i] < 3) { sizes[i]++; extra--; }
                }

                var requests = new List<ContentRequest>();
                var groups = new List<List<DateTime>>();
                int at = 0;
                for (int i = 0; i < 55; i++)
                {
                    var group = dates.Skip(at).Take(sizes[i]).ToList();
                    at += sizes[i];
                    groups.Add(group);

                    Customer customer = weighted[rnd.Next(weighted.Count)];
                    DateTime first = group[0];
                    string topic = Topics[customer.ContentType][rnd.Next(3)];
                    requests.Add(new ContentRequest
                    {
                        CustomerId = customer.CustomerId,
                        RequestedById = customer.ManagerId ?? admin.EmployeeId,
                        Brief = topic + ". " + (sizes[i] > 1 ? sizes[i] + " videos, vertical." : "One video, vertical."),
                        DueDate = first.Date.AddDays(rnd.Next(7, 15)),
                        Status = ContentRequestStatus.Approved,
                        ReviewedById = admin.EmployeeId,
                        ReviewedAt = first.AddHours(-rnd.Next(2, 20)),
                        CreatedAt = first.AddDays(-rnd.Next(1, 3)).AddHours(-rnd.Next(1, 6))
                    });
                }

                // ---------- other requests so the request screens are not only "Approved" ----------
                int[] dueIn = { 2, 4, 6, 9, 14, 20 };
                for (int i = 0; i < 6; i++)
                {
                    Customer c = weighted[rnd.Next(weighted.Count)];
                    requests.Add(new ContentRequest
                    {
                        CustomerId = c.CustomerId,
                        RequestedById = c.ManagerId ?? admin.EmployeeId,
                        Brief = Topics[c.ContentType][rnd.Next(3)] + ". Waiting for approval.",
                        DueDate = today.AddDays(dueIn[i]),
                        Status = ContentRequestStatus.Pending,
                        CreatedAt = now.AddDays(-rnd.Next(0, 9)).AddHours(-rnd.Next(1, 10))
                    });
                }
                for (int i = 0; i < 4; i++)
                {
                    Customer c = weighted[rnd.Next(weighted.Count)];
                    DateTime created = now.AddDays(-rnd.Next(20, 60));
                    requests.Add(new ContentRequest
                    {
                        CustomerId = c.CustomerId,
                        RequestedById = c.ManagerId ?? admin.EmployeeId,
                        Brief = Topics[c.ContentType][rnd.Next(3)] + ". Needs a clearer direction.",
                        DueDate = created.Date.AddDays(10),
                        Status = ContentRequestStatus.Rejected,
                        ReviewedById = admin.EmployeeId,
                        ReviewedAt = created.AddDays(1),
                        ReviewNote = "The brief is too broad. Please add the platform and the key message.",
                        CreatedAt = created
                    });
                }
                for (int i = 0; i < 2; i++)
                {
                    Customer c = weighted[rnd.Next(weighted.Count)];
                    requests.Add(new ContentRequest
                    {
                        CustomerId = c.CustomerId,
                        RequestedById = c.ManagerId ?? admin.EmployeeId,
                        Brief = Topics[c.ContentType][rnd.Next(3)] + ". Customer changed their mind.",
                        DueDate = today.AddDays(-rnd.Next(5, 20)),
                        Status = ContentRequestStatus.Cancelled,
                        CreatedAt = now.AddDays(-rnd.Next(30, 50))
                    });
                }

                // ---------- the platforms of each of the 100 deliverables: about 45% one, 38% two, 17% three ----------
                var platformPool = new List<Platform>();
                for (int i = 0; i < 40; i++) platformPool.Add(Platform.TikTok);
                for (int i = 0; i < 32; i++) platformPool.Add(Platform.Instagram);
                for (int i = 0; i < 22; i++) platformPool.Add(Platform.Facebook);
                for (int i = 0; i < 14; i++) platformPool.Add(Platform.YouTube);
                for (int i = 0; i < 6; i++) platformPool.Add(Platform.Other);

                var platformSets = new List<List<Platform>>();
                for (int i = 0; i < 100; i++)
                {
                    int roll = rnd.Next(100);
                    int count = roll < 45 ? 1 : roll < 83 ? 2 : 3;
                    var set = new List<Platform>();
                    while (set.Count < count)
                    {
                        Platform p = platformPool[rnd.Next(platformPool.Count)];
                        if (!set.Contains(p)) set.Add(p);
                    }
                    set.Sort();
                    platformSets.Add(set);
                }

                // a request suggests the platforms its deliverables use (not on the pending, rejected or cancelled ones)
                int skip = 0;
                for (int r = 0; r < 55; r++)
                {
                    var union = platformSets.Skip(skip).Take(sizes[r]).SelectMany(p => p).Distinct().OrderBy(p => p);
                    skip += sizes[r];
                    requests[r].Platforms = union.Select(p => new ContentRequestPlatform { Platform = p }).ToList();
                }

                await using var tx = await ctx.Database.BeginTransactionAsync();
                ctx.ContentRequests.AddRange(requests);
                await ctx.SaveChangesAsync();

                // ---------- 100 deliverables at every production step ----------
                // Older ones are further along. Most of the rest wait in editing and filming, so Workflow Bottlenecks has a clear peak.
                var steps = new List<DeliverableStatus>();
                void Add(DeliverableStatus s, int n) { for (int i = 0; i < n; i++) steps.Add(s); }
                Add(DeliverableStatus.Scheduled, 18);
                Add(DeliverableStatus.CaptionReview, 5);
                Add(DeliverableStatus.Approved, 7);
                Add(DeliverableStatus.ForApproval, 12);
                Add(DeliverableStatus.InEditing, 24);
                Add(DeliverableStatus.Filmed, 20);
                Add(DeliverableStatus.Assigned, 14);

                // position in time (0 = oldest) with some noise decides how far along each one is
                var order = Enumerable.Range(0, 100).OrderBy(i => i + rnd.Next(-15, 16)).ToList();
                var stepOf = new DeliverableStatus[100];
                for (int pos = 0; pos < 100; pos++) stepOf[order[pos]] = steps[pos];

                var deliverables = new List<Deliverable>();
                int n = 0;
                for (int r = 0; r < 55; r++)
                {
                    for (int k = 0; k < sizes[r]; k++, n++)
                    {
                        DateTime created = groups[r][k];
                        DeliverableStatus status = stepOf[n];
                        var d = new Deliverable
                        {
                            ContentRequestId = requests[r].ContentRequestId,
                            Platforms = platformSets[n].Select(p => new DeliverablePlatform { Platform = p }).ToList(),
                            Title = requests[r].Brief.Split('.')[0] + (sizes[r] > 1 ? " (" + (k + 1) + " of " + sizes[r] + ")" : ""),
                            VideographerId = videographers[rnd.Next(videographers.Count)].EmployeeId,
                            EditorId = editors[rnd.Next(editors.Count)].EmployeeId,
                            SocialMediaManagerId = managers[rnd.Next(managers.Count)].EmployeeId,
                            Status = status,
                            CreatedAt = created
                        };

                        if (status >= DeliverableStatus.Filmed) d.RawFootageLink = "https://drive.sample.momentum.test/raw/" + (n + 1);
                        if (status >= DeliverableStatus.ForApproval) d.EditedVideoLink = "https://drive.sample.momentum.test/edit/" + (n + 1);
                        if (status >= DeliverableStatus.CaptionReview)
                        {
                            string baseCaption = requests[r].Brief.Split('.')[0] + ". Save this for later and tell us what you think in the comments.";
                            bool sameCaption = d.Platforms.Count == 1 || rnd.Next(100) < 60;
                            bool sameTime = d.Platforms.Count == 1 || rnd.Next(100) < 55;

                            DateTime postDay = status == DeliverableStatus.Scheduled ? created.Date.AddDays(rnd.Next(4, 16)) : today.AddDays(rnd.Next(2, 10));
                            DateTime postAt = postDay.AddHours(rnd.Next(9, 21)).AddMinutes(rnd.Next(0, 4) * 15);

                            foreach (var row in d.Platforms)
                            {
                                row.Caption = sameCaption ? baseCaption + " #momentum" : baseCaption + " " + PlatformTag(row.Platform);
                                row.PostAt = sameTime ? postAt : postAt.AddDays(rnd.Next(0, 3)).AddHours(rnd.Next(-2, 4));
                            }
                        }

                        // a few were sent back once: a video back to editing, a caption back to the approved video
                        if (status == DeliverableStatus.InEditing && rnd.Next(4) == 0) d.ReviewNote = VideoNotes[rnd.Next(VideoNotes.Length)];
                        if (status == DeliverableStatus.Approved && rnd.Next(3) == 0) d.ReviewNote = CaptionNotes[rnd.Next(CaptionNotes.Length)];

                        deliverables.Add(d);
                    }
                }
                ctx.Deliverables.AddRange(deliverables);
                await ctx.SaveChangesAsync();

                await tx.CommitAsync();
                logger.LogInformation("Production sample data added to Tenant C: {Requests} requests, {Deliverables} deliverables.",
                    requests.Count, deliverables.Count);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Production sample data for Tenant C failed. Nothing was added.");
            }
        }
    }
}