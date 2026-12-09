using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.seeding
{
    // Optional sample data for Tenant C (the one with branches): 50 customers, 50 contracts, 50 retainers and 50 payments,
    // so the Business Intelligence charts have something to show. Same rules as the Tenant A sample data:
    //  - it only ADDS rows and never touches existing records
    //  - every sample customer has an email ending in @sample.momentum.test; if any exist it does nothing (safe to run twice)
    //  - existing branches, managers, the admin and the tiers (Starter / Growth / Scale) are reused; nothing else is created
    // The 50 customers have all-different names. Dates are fixed (Jan to Dec 2026) so the charts are the same every run.
    public static class TenantCSampleDataSeeder
    {
        private const string Marker = "@sample.momentum.test";

        private sealed class Row
        {
            public string? Promo;
            public string Name, ContentType, Branch, Notes, Mobile, Tier, RetainerStatus, ContractStatus, PayStatus, RecordedBy;
            public DateTime Added, RetainerStart, Signed, Expiry, PayMonth, PaidDate;
            public DateTime? RetainerEnd;

            public Row(string name, string contentType, string branch, string notes, string mobile, DateTime added, string tier, string? promo,
                       DateTime retainerStart, DateTime? retainerEnd, string retainerStatus, DateTime signed, DateTime expiry, string contractStatus,
                       DateTime payMonth, DateTime paidDate, string payStatus, string recordedBy)
            {
                Name = name; ContentType = contentType; Branch = branch; Notes = notes; Mobile = mobile; Added = added; Tier = tier; Promo = promo;
                RetainerStart = retainerStart; RetainerEnd = retainerEnd; RetainerStatus = retainerStatus; Signed = signed; Expiry = expiry;
                ContractStatus = contractStatus; PayMonth = payMonth; PaidDate = paidDate; PayStatus = payStatus; RecordedBy = recordedBy;
            }

            public string Email => Name.ToLower().Replace(' ', '.') + Marker;
        }

        private static DateTime D(int y, int m, int d) => new DateTime(y, m, d);

        private static readonly Row[] Rows =
        {
            new Row("Jacqueline Sharpe", "Fashion", "South", "Fashion and styling creator, about 1.2M followers on Facebook Reels, wants 3 short videos a week.", "+63 968 258 2211", D(2025, 11, 29), "Starter", null, D(2025, 12, 6), null, "Active", D(2025, 12, 3), D(2026, 12, 3), "Active", D(2026, 11, 1), D(2026, 11, 15), "Paid", "Admin"),
            new Row("Blaire Valentine", "Beauty", "North", "Beauty and skincare creator, about 1.2M followers on YouTube, wants weekly vlog.", "+63 956 168 5243", D(2025, 12, 4), "Growth", null, D(2025, 12, 11), null, "Active", D(2025, 12, 8), D(2026, 12, 8), "Active", D(2026, 7, 1), D(2026, 7, 8), "Paid", "Manager"),
            new Row("Irma Tolentino", "Beauty", "Main", "Beauty and skincare creator, about 18K followers on Instagram, wants 3 short videos a week.", "+63 982 388 3419", D(2025, 11, 18), "Starter", null, D(2025, 12, 14), null, "Active", D(2025, 12, 12), D(2026, 12, 12), "Active", D(2026, 7, 1), D(2026, 7, 24), "Paid", "Admin"),
            new Row("Dante Villareal", "Lifestyle", "North", "Daily-life creator, about 1.2M followers on YouTube, wants 2 videos a week.", "+63 957 595 9130", D(2026, 5, 30), "Growth", "Sample: Summer Growth Boost 15%", D(2026, 6, 8), null, "Paused", D(2026, 6, 6), D(2027, 6, 6), "Active", D(2026, 10, 1), D(2026, 10, 18), "Paid", "Manager"),
            new Row("Selene Marquez", "Entertainment", "Main", "Comedy and entertainment creator, about 240K followers on YouTube, wants 4 videos a month.", "+63 964 926 4071", D(2025, 11, 24), "Growth", null, D(2025, 12, 19), null, "Active", D(2025, 12, 17), D(2026, 12, 17), "Active", D(2026, 11, 1), D(2026, 11, 23), "Paid", "Admin"),
            new Row("Rhett Callahan", "Lifestyle", "South", "Daily-life creator, about 650K followers on Instagram, wants 3 short videos a week.", "+63 988 532 2355", D(2025, 12, 6), "Growth", null, D(2025, 12, 23), null, "Active", D(2025, 12, 22), D(2026, 12, 22), "Active", D(2026, 7, 1), D(2026, 7, 9), "Paid", "Manager"),
            new Row("Odessa Palacios", "Education", "North", "Study and tutorial creator, about 120K followers on TikTok, wants daily stories plus 2 reels a week.", "+63 918 766 1821", D(2025, 12, 15), "Starter", null, D(2025, 12, 28), null, "Active", D(2025, 12, 28), D(2026, 12, 28), "Active", D(2026, 9, 1), D(2026, 9, 7), "Voided", "Admin"),
            new Row("Lorenzo Ashford", "Fashion", "North", "Fashion and styling creator, about 120K followers on Instagram, wants 3 short videos a week.", "+63 921 529 7223", D(2026, 4, 3), "Scale", null, D(2026, 4, 25), D(2026, 10, 23), "Cancelled", D(2026, 4, 23), D(2026, 10, 23), "Expired", D(2026, 7, 1), D(2026, 7, 3), "Paid", "Manager"),
            new Row("Cora Magsaysay", "Gaming", "South", "Gaming streamer, about 18K followers on Instagram, wants weekly vlog.", "+63 972 786 6782", D(2026, 2, 16), "Starter", null, D(2026, 3, 15), null, "Paused", D(2026, 3, 11), D(2027, 3, 11), "Active", D(2026, 10, 1), D(2026, 10, 25), "Paid", "Admin"),
            new Row("Tobias Wren", "Fitness", "Main", "Fitness coach, about 18K followers on Instagram, wants 2 videos a week.", "+63 929 890 9560", D(2025, 12, 17), "Growth", null, D(2026, 1, 16), null, "Active", D(2026, 1, 16), D(2027, 1, 16), "Active", D(2026, 9, 1), D(2026, 9, 16), "Paid", "Manager"),
            new Row("Analyn Pangilinan", "Travel", "South", "Travel creator, about 1.2M followers on Instagram, wants daily stories plus 2 reels a week.", "+63 961 430 2240", D(2026, 1, 20), "Starter", null, D(2026, 1, 24), D(2027, 1, 23), "Active", D(2026, 1, 23), D(2027, 1, 23), "Active", D(2026, 9, 1), D(2026, 9, 14), "Paid", "Admin"),
            new Row("Vivian Okafor", "Fashion", "North", "Fashion and styling creator, about 410K followers on YouTube, wants daily stories plus 2 reels a week.", "+63 994 889 5516", D(2026, 1, 9), "Starter", null, D(2026, 1, 15), D(2027, 1, 14), "Active", D(2026, 1, 14), D(2027, 1, 14), "Active", D(2026, 8, 1), D(2026, 8, 3), "Paid", "Manager"),
            new Row("Joaquin Esguerra", "Beauty", "Main", "Beauty and skincare creator, about 120K followers on TikTok, wants 4 videos a month.", "+63 994 108 7149", D(2026, 5, 13), "Growth", "Sample: Summer Growth Boost 15%", D(2026, 6, 4), D(2027, 6, 3), "Active", D(2026, 6, 3), D(2027, 6, 3), "Active", D(2026, 11, 1), D(2026, 11, 8), "Paid", "Admin"),
            new Row("Penelope Hartwell", "Gaming", "South", "Gaming streamer, about 120K followers on Instagram, wants 2 videos a week.", "+63 964 975 7327", D(2026, 5, 21), "Scale", null, D(2026, 6, 3), null, "Active", D(2026, 6, 1), D(2027, 6, 1), "Active", D(2026, 7, 1), D(2026, 7, 9), "Paid", "Manager"),
            new Row("Ramil Dizon", "Finance", "North", "Personal finance educator, about 410K followers on Facebook Reels, wants daily stories plus 2 reels a week.", "+63 992 455 4154", D(2026, 7, 11), "Starter", null, D(2026, 7, 24), null, "Active", D(2026, 7, 24), D(2027, 7, 24), "Active", D(2026, 11, 1), D(2026, 11, 11), "Paid", "Admin"),
            new Row("Sasha Lockhart", "Travel", "South", "Travel creator, about 75K followers on Facebook Reels, wants 3 short videos a week.", "+63 980 575 8069", D(2026, 9, 6), "Starter", null, D(2026, 9, 18), null, "Active", D(2026, 9, 15), D(2027, 9, 15), "Active", D(2026, 10, 1), D(2026, 10, 17), "Paid", "Manager"),
            new Row("Emmanuel Ocampo", "Other", "South", "Niche creator, about 1.2M followers on TikTok, wants 2 videos a week.", "+63 966 513 6828", D(2026, 2, 3), "Starter", null, D(2026, 2, 12), D(2026, 8, 11), "Cancelled", D(2026, 2, 11), D(2026, 8, 11), "Expired", D(2026, 5, 1), D(2026, 5, 6), "Paid", "Admin"),
            new Row("Fiona Delacroix", "Fashion", "North", "Fashion and styling creator, about 410K followers on Facebook Reels, wants 2 videos a week.", "+63 987 458 1448", D(2026, 7, 17), "Growth", null, D(2026, 8, 6), null, "Active", D(2026, 8, 4), D(2027, 8, 4), "Active", D(2026, 9, 1), D(2026, 9, 11), "Paid", "Manager"),
            new Row("Basilio Cabrera", "Food", "North", "Food and recipe creator, about 1.2M followers on TikTok, wants 2 videos a week.", "+63 917 569 6397", D(2026, 7, 24), "Growth", "Sample: Summer Growth Boost 15%", D(2026, 8, 8), null, "Active", D(2026, 8, 4), D(2027, 8, 4), "Active", D(2026, 10, 1), D(2026, 10, 18), "Paid", "Admin"),
            new Row("Naomi Whitlock", "Lifestyle", "South", "Daily-life creator, about 42K followers on TikTok, wants daily stories plus 2 reels a week.", "+63 967 508 3874", D(2026, 6, 28), "Scale", null, D(2026, 7, 10), D(2027, 7, 6), "Active", D(2026, 7, 6), D(2027, 7, 6), "Active", D(2026, 11, 1), D(2026, 11, 4), "Paid", "Manager"),
            new Row("Renato Salazar", "Fashion", "Main", "Fashion and styling creator, about 410K followers on TikTok, wants 4 videos a month.", "+63 935 578 9256", D(2026, 4, 20), "Scale", null, D(2026, 5, 6), null, "Paused", D(2026, 5, 4), D(2027, 5, 4), "Active", D(2026, 8, 1), D(2026, 8, 10), "Paid", "Admin"),
            new Row("Delphine Archer", "Food", "Main", "Food and recipe creator, about 410K followers on TikTok, wants 2 videos a week.", "+63 920 295 9697", D(2026, 7, 28), "Growth", "Sample: Summer Growth Boost 15%", D(2026, 8, 10), null, "Active", D(2026, 8, 7), D(2027, 8, 7), "Active", D(2026, 10, 1), D(2026, 10, 3), "Paid", "Manager"),
            new Row("Kristoff Mendoza", "Fashion", "North", "Fashion and styling creator, about 18K followers on Instagram, wants weekly vlog.", "+63 953 304 2138", D(2026, 2, 4), "Growth", null, D(2026, 2, 10), null, "Active", D(2026, 2, 6), D(2027, 2, 6), "Active", D(2026, 10, 1), D(2026, 10, 13), "Paid", "Admin"),
            new Row("Yvette Montgomery", "Fashion", "North", "Fashion and styling creator, about 75K followers on YouTube, wants weekly vlog.", "+63 946 251 2907", D(2026, 8, 24), "Starter", null, D(2026, 9, 6), D(2027, 9, 3), "Active", D(2026, 9, 3), D(2027, 9, 3), "Active", D(2026, 11, 1), D(2026, 11, 4), "Paid", "Manager"),
            new Row("Gideon Abella", "Beauty", "South", "Beauty and skincare creator, about 120K followers on Facebook Reels, wants 3 short videos a week.", "+63 950 575 4507", D(2025, 12, 11), "Starter", null, D(2026, 1, 10), D(2026, 7, 9), "Cancelled", D(2026, 1, 9), D(2026, 7, 9), "Expired", D(2026, 5, 1), D(2026, 5, 21), "Paid", "Admin"),
            new Row("Liana Castellano", "Fitness", "North", "Fitness coach, about 410K followers on Facebook Reels, wants 3 short videos a week.", "+63 934 963 6234", D(2026, 1, 23), "Starter", null, D(2026, 2, 1), D(2027, 2, 1), "Active", D(2026, 2, 1), D(2027, 2, 1), "Active", D(2026, 7, 1), D(2026, 7, 13), "Paid", "Manager"),
            new Row("Teodoro Ilagan", "Entertainment", "Main", "Comedy and entertainment creator, about 1.2M followers on Instagram, wants 2 videos a week.", "+63 993 557 6956", D(2026, 6, 4), "Starter", null, D(2026, 6, 8), null, "Active", D(2026, 6, 4), D(2027, 6, 4), "Active", D(2026, 9, 1), D(2026, 9, 13), "Paid", "Admin"),
            new Row("Marisol Fontaine", "Beauty", "Main", "Beauty and skincare creator, about 18K followers on TikTok, wants weekly vlog.", "+63 917 900 1581", D(2026, 9, 15), "Growth", null, D(2026, 9, 23), D(2027, 9, 21), "Active", D(2026, 9, 21), D(2027, 9, 21), "Active", D(2026, 10, 1), D(2026, 10, 9), "Paid", "Manager"),
            new Row("Harvey Ledesma", "Finance", "Main", "Personal finance educator, about 42K followers on Facebook Reels, wants 4 videos a month.", "+63 990 417 7531", D(2026, 2, 1), "Scale", null, D(2026, 3, 3), null, "Paused", D(2026, 2, 28), D(2027, 2, 28), "Active", D(2026, 6, 1), D(2026, 6, 17), "Paid", "Admin"),
            new Row("Cassandra Boone", "Gaming", "South", "Gaming streamer, about 410K followers on YouTube, wants 2 videos a week.", "+63 949 959 4258", D(2026, 4, 30), "Growth", null, D(2026, 5, 10), null, "Active", D(2026, 5, 10), D(2027, 5, 10), "Active", D(2026, 10, 1), D(2026, 10, 16), "Voided", "Manager"),
            new Row("Arnel Soriano", "Tech", "South", "Tech reviewer, about 240K followers on YouTube, wants 4 videos a month.", "+63 923 648 5097", D(2026, 3, 31), "Growth", "Sample: Launch Promo 10%", D(2026, 4, 19), null, "Active", D(2026, 4, 16), D(2027, 4, 16), "Active", D(2026, 11, 1), D(2026, 11, 23), "Paid", "Admin"),
            new Row("Ingrid Halvorsen", "Gaming", "South", "Gaming streamer, about 1.2M followers on TikTok, wants daily stories plus 2 reels a week.", "+63 953 637 8464", D(2026, 9, 2), "Starter", null, D(2026, 9, 17), D(2027, 9, 15), "Active", D(2026, 9, 15), D(2027, 9, 15), "Active", D(2026, 10, 1), D(2026, 10, 15), "Paid", "Manager"),
            new Row("Nico Ramirez", "Lifestyle", "Main", "Daily-life creator, about 240K followers on Facebook Reels, wants 2 videos a week.", "+63 977 248 5125", D(2026, 5, 11), "Scale", null, D(2026, 6, 9), null, "Active", D(2026, 6, 9), D(2027, 6, 9), "Active", D(2026, 10, 1), D(2026, 10, 10), "Paid", "Admin"),
            new Row("Bernadette Quiroz", "Food", "North", "Food and recipe creator, about 1.2M followers on TikTok, wants 3 short videos a week.", "+63 959 116 1520", D(2026, 3, 5), "Growth", null, D(2026, 3, 13), null, "Active", D(2026, 3, 10), D(2027, 3, 10), "Active", D(2026, 7, 1), D(2026, 7, 26), "Paid", "Manager"),
            new Row("Elias Thornton", "Travel", "Main", "Travel creator, about 75K followers on TikTok, wants 4 videos a month.", "+63 964 306 6080", D(2026, 2, 25), "Scale", "Sample: Launch Promo 10%", D(2026, 3, 1), null, "Active", D(2026, 2, 26), D(2027, 2, 26), "Active", D(2026, 6, 1), D(2026, 6, 18), "Paid", "Admin"),
            new Row("Precious Alcantara", "Entertainment", "Main", "Comedy and entertainment creator, about 18K followers on TikTok, wants 3 short videos a week.", "+63 935 404 2582", D(2026, 4, 18), "Growth", null, D(2026, 5, 9), null, "Active", D(2026, 5, 9), D(2027, 5, 9), "Active", D(2026, 8, 1), D(2026, 8, 8), "Paid", "Manager"),
            new Row("Silas Montenegro", "Travel", "Main", "Travel creator, about 120K followers on Instagram, wants 4 videos a month.", "+63 936 828 6626", D(2026, 7, 29), "Starter", null, D(2026, 8, 10), null, "Active", D(2026, 8, 6), D(2027, 8, 6), "Active", D(2026, 10, 1), D(2026, 10, 12), "Paid", "Admin"),
            new Row("Rosalind Pacheco", "Fashion", "Main", "Fashion and styling creator, about 120K followers on Facebook Reels, wants 4 videos a month.", "+63 987 689 6937", D(2026, 5, 11), "Starter", null, D(2026, 6, 9), null, "Active", D(2026, 6, 7), D(2027, 6, 7), "Active", D(2026, 9, 1), D(2026, 9, 15), "Voided", "Manager"),
            new Row("Vince Dellosa", "Gaming", "North", "Gaming streamer, about 120K followers on Facebook Reels, wants 2 videos a week.", "+63 927 916 8494", D(2026, 1, 21), "Growth", "Sample: Launch Promo 10%", D(2026, 2, 7), D(2026, 8, 3), "Cancelled", D(2026, 2, 3), D(2026, 8, 3), "Expired", D(2026, 8, 1), D(2026, 8, 5), "Paid", "Admin"),
            new Row("Daphne Ellison", "Fitness", "North", "Fitness coach, about 1.2M followers on TikTok, wants daily stories plus 2 reels a week.", "+63 977 851 3335", D(2026, 7, 2), "Starter", null, D(2026, 7, 6), null, "Active", D(2026, 7, 1), D(2027, 7, 1), "Active", D(2026, 11, 1), D(2026, 11, 11), "Paid", "Manager"),
            new Row("Jericho Navarro", "Finance", "Main", "Personal finance educator, about 240K followers on TikTok, wants 2 videos a week.", "+63 943 206 9611", D(2026, 2, 23), "Starter", "Sample: Launch Promo 10%", D(2026, 3, 3), null, "Active", D(2026, 2, 27), D(2027, 2, 27), "Active", D(2026, 8, 1), D(2026, 8, 23), "Paid", "Admin"),
            new Row("Thalia Beaumont", "Food", "South", "Food and recipe creator, about 42K followers on Instagram, wants 4 videos a month.", "+63 969 491 6099", D(2026, 6, 11), "Scale", null, D(2026, 6, 17), null, "Paused", D(2026, 6, 14), D(2027, 6, 14), "Active", D(2026, 10, 1), D(2026, 10, 20), "Paid", "Manager"),
            new Row("Carlito Evangelista", "Beauty", "Main", "Beauty and skincare creator, about 75K followers on Instagram, wants weekly vlog.", "+63 970 984 4815", D(2026, 8, 7), "Growth", "Sample: Summer Growth Boost 15%", D(2026, 8, 12), null, "Active", D(2026, 8, 10), D(2027, 8, 10), "Active", D(2026, 10, 1), D(2026, 10, 18), "Paid", "Admin"),
            new Row("Mirabel Santiago", "Beauty", "Main", "Beauty and skincare creator, about 240K followers on TikTok, wants 4 videos a month.", "+63 919 791 3183", D(2026, 4, 17), "Scale", null, D(2026, 5, 15), null, "Paused", D(2026, 5, 12), D(2027, 5, 12), "Active", D(2026, 10, 1), D(2026, 10, 6), "Paid", "Manager"),
            new Row("Quentin Aldridge", "Finance", "Main", "Personal finance educator, about 410K followers on Instagram, wants 2 videos a week.", "+63 980 296 6781", D(2026, 5, 1), "Starter", null, D(2026, 5, 20), null, "Active", D(2026, 5, 18), D(2027, 5, 18), "Active", D(2026, 9, 1), D(2026, 9, 9), "Paid", "Admin"),
            new Row("Lourdes Maglaya", "Travel", "South", "Travel creator, about 240K followers on Instagram, wants 3 short videos a week.", "+63 979 884 2448", D(2026, 7, 5), "Growth", "Sample: Summer Growth Boost 15%", D(2026, 7, 22), null, "Active", D(2026, 7, 20), D(2027, 7, 20), "Active", D(2026, 8, 1), D(2026, 8, 19), "Paid", "Manager"),
            new Row("Ronan Hargrove", "Education", "Main", "Study and tutorial creator, about 1.2M followers on Facebook Reels, wants 3 short videos a week.", "+63 985 804 9879", D(2026, 7, 31), "Starter", null, D(2026, 8, 7), null, "Active", D(2026, 8, 6), D(2027, 8, 6), "Active", D(2026, 8, 1), D(2026, 8, 8), "Paid", "Admin"),
            new Row("Zandra Villanueva", "Fashion", "Main", "Fashion and styling creator, about 410K followers on TikTok, wants 3 short videos a week.", "+63 979 971 6176", D(2025, 12, 31), "Starter", null, D(2026, 1, 18), D(2026, 6, 13), "Cancelled", D(2026, 1, 13), D(2027, 1, 13), "Terminated", D(2026, 5, 1), D(2026, 5, 9), "Paid", "Manager"),
            new Row("Edgardo Pineda", "Gaming", "South", "Gaming streamer, about 240K followers on TikTok, wants 2 videos a week.", "+63 969 314 8426", D(2026, 3, 13), "Scale", "Sample: Launch Promo 10%", D(2026, 4, 8), D(2026, 7, 25), "Cancelled", D(2026, 4, 5), D(2027, 4, 5), "Terminated", D(2026, 7, 1), D(2026, 7, 23), "Paid", "Admin"),
            new Row("Winona Pryce", "Entertainment", "North", "Comedy and entertainment creator, about 120K followers on Instagram, wants daily stories plus 2 reels a week.", "+63 920 704 8605", D(2026, 8, 18), "Starter", null, D(2026, 9, 8), D(2027, 9, 6), "Active", D(2026, 9, 6), D(2027, 9, 6), "Active", D(2026, 11, 1), D(2026, 11, 8), "Voided", "Manager")
        };

        public static async Task SeedTenantCAsync(IServiceProvider services, ILogger logger)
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
                    logger.LogWarning("Sample data: Tenant C was not found.");
                    return;
                }

                using var ctx = tenants.Create("C", db.ServerName, db.DatabaseName);

                if (await ctx.Customers.AnyAsync(c => c.Email != null && c.Email.EndsWith(Marker)))
                {
                    logger.LogInformation("Sample data: already added to Tenant C, skipping.");
                    return;
                }

                var branches = await ctx.Branches.ToListAsync();
                var employees = await ctx.Employees.Where(e => e.IsActive).OrderBy(e => e.EmployeeId).ToListAsync();
                var tiers = await ctx.RetainerTiers.ToListAsync();
                var admin = employees.FirstOrDefault(e => e.Role == Role.Admin) ?? employees.FirstOrDefault(e => e.Role == Role.Manager);

                var missingBranch = Rows.Select(r => r.Branch).Distinct().FirstOrDefault(b => !branches.Any(x => x.Name == b));
                var missingTier = Rows.Select(r => r.Tier).Distinct().FirstOrDefault(t => !tiers.Any(x => x.Name == t));
                if (admin == null || missingBranch != null || missingTier != null)
                {
                    logger.LogWarning("Sample data: Tenant C needs an admin, the branches Main, North and South, and the tiers Starter, Growth and Scale. Missing: {Missing}.",
                        admin == null ? "admin" : missingBranch ?? missingTier);
                    return;
                }

                var taken = (await ctx.Customers.Select(c => c.Name).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);
                if (Rows.Any(r => taken.Contains(r.Name)))
                {
                    logger.LogWarning("Sample data: a sample name already exists in Tenant C, nothing was added.");
                    return;
                }

                await using var tx = await ctx.Database.BeginTransactionAsync();

                // ---------- promotions (not counted in the 200) ----------
                if (!await ctx.Promotions.AnyAsync(p => p.Name.StartsWith("Sample:")))
                {
                    int Tier(string name) => tiers.First(t => t.Name == name).RetainerTierId;
                    ctx.Promotions.AddRange(
                        new Promotion { Name = "Sample: Launch Promo 10%", PercentOff = 10m, StartDate = D(2026, 2, 1), EndDate = D(2026, 4, 30), IsActive = true },
                        new Promotion { Name = "Sample: Summer Growth Boost 15%", PercentOff = 15m, RetainerTierId = Tier("Growth"), StartDate = D(2026, 6, 1), EndDate = D(2026, 8, 31), IsActive = true },
                        new Promotion { Name = "Sample: Holiday Starter Deal 20%", PercentOff = 20m, RetainerTierId = Tier("Starter"), StartDate = D(2026, 10, 15), EndDate = D(2026, 12, 31), IsActive = true });
                    await ctx.SaveChangesAsync();
                }
                var promotions = await ctx.Promotions.Where(p => p.Name.StartsWith("Sample:")).ToListAsync();

                // ---------- 50 customers: each branch's own manager looks after them ----------
                var customers = new List<Customer>();
                foreach (Row r in Rows)
                {
                    Branch branch = branches.First(b => b.Name == r.Branch);
                    Employee? manager = employees.FirstOrDefault(e => e.Role == Role.Manager && e.BranchId == branch.BranchId);
                    customers.Add(new Customer
                    {
                        BranchId = branch.BranchId,
                        ManagerId = manager?.EmployeeId,
                        Name = r.Name,
                        Email = r.Email,
                        MobileNumber = r.Mobile,
                        InternalNotes = r.Notes,
                        ContentType = Enum.Parse<ContentType>(r.ContentType),
                        Status = Enum.Parse<CustomerStatus>(r.RetainerStatus == "Cancelled" ? "Churned" : r.RetainerStatus),
                        DateAdded = r.Added
                    });
                }
                ctx.Customers.AddRange(customers);
                await ctx.SaveChangesAsync();

                // ---------- 50 contracts ----------
                var contracts = new List<Contract>();
                for (int i = 0; i < Rows.Length; i++)
                    contracts.Add(new Contract
                    {
                        CustomerId = customers[i].CustomerId,
                        Version = 1,
                        SignedDate = Rows[i].Signed,
                        ExpiryDate = Rows[i].Expiry,
                        Status = Enum.Parse<ContractStatus>(Rows[i].ContractStatus)
                    });
                ctx.Contracts.AddRange(contracts);

                // ---------- 50 retainers ----------
                var retainers = new List<Retainer>();
                for (int i = 0; i < Rows.Length; i++)
                {
                    Row r = Rows[i];
                    retainers.Add(new Retainer
                    {
                        CustomerId = customers[i].CustomerId,
                        RetainerTierId = tiers.First(t => t.Name == r.Tier).RetainerTierId,
                        PromotionId = r.Promo == null ? (int?)null : promotions.First(p => p.Name == r.Promo).PromotionId,
                        StartDate = r.RetainerStart,
                        EndDate = r.RetainerEnd,
                        Status = Enum.Parse<RetainerStatus>(r.RetainerStatus)
                    });
                }
                ctx.Retainers.AddRange(retainers);
                await ctx.SaveChangesAsync();

                // ---------- 50 payments: the tier's fee less any promotion, one per retainer, spread over the months ----------
                var payments = new List<Payment>();
                for (int i = 0; i < Rows.Length; i++)
                {
                    Row r = Rows[i];
                    decimal fee = tiers.First(t => t.RetainerTierId == retainers[i].RetainerTierId).MonthlyFee;
                    decimal pct = r.Promo == null ? 0m : promotions.First(p => p.Name == r.Promo).PercentOff;
                    payments.Add(new Payment
                    {
                        RetainerId = retainers[i].RetainerId,
                        ForMonth = r.PayMonth,
                        Amount = Math.Round(fee * (1 - pct / 100m), 2),
                        PaidDate = r.PaidDate,
                        RecordedById = r.RecordedBy == "Manager" ? (customers[i].ManagerId ?? admin.EmployeeId) : admin.EmployeeId,
                        Status = Enum.Parse<PaymentStatus>(r.PayStatus)
                    });
                }
                ctx.Payments.AddRange(payments);
                await ctx.SaveChangesAsync();

                await tx.CommitAsync();
                logger.LogInformation("Sample data added to Tenant C: {Customers} customers, {Contracts} contracts, {Retainers} retainers, {Payments} payments.",
                    customers.Count, contracts.Count, retainers.Count, payments.Count);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Sample data for Tenant C failed. Nothing was added.");
            }
        }
    }
}