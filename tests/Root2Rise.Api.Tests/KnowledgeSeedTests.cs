using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Root2Rise.Api.Data;
using Root2Rise.Api.Services;

namespace Root2Rise.Api.Tests;

public sealed class KnowledgeSeedTests
{
    [Fact]
    public async Task SeedsEveryReferenceCategoryAdditivelyAndIdempotentlyWithSearchableContent()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connection));
        services.AddIdentityCore<AppUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>();
        await using var provider = services.BuildServiceProvider();

        using (var scope = provider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.Database.EnsureCreatedAsync();
            db.KnowledgeEntries.Add(new KnowledgeEntry
            {
                Title = "My saved safety note",
                Category = "Safety",
                Content = "Keep the original note unchanged.",
                ArabicTitle = "ملاحظة محفوظة",
                ArabicContent = "يجب الحفاظ على الملاحظة."
            });
            db.KnowledgeEntries.Add(new KnowledgeEntry
            {
                Title = "Water at the soil line",
                Category = "Care",
                Content = "Existing unpublished content must not be overwritten.",
                IsPublished = false
            });
            await db.SaveChangesAsync();
        }

        await SeedData.InitializeAsync(provider);

        int seededCount;
        using (var scope = provider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var entries = await db.KnowledgeEntries.AsNoTracking().ToListAsync();
            var categories = new[] { "Care", "Plant health", "Pest", "Seasonal", "Safety" };
            foreach (var category in categories)
                Assert.True(entries.Count(entry => entry.Category == category && entry.IsPublished) >= 2, $"Expected at least two published {category} entries.");

            var preserved = Assert.Single(entries, entry => entry.Title == "My saved safety note");
            Assert.Equal("Safety", preserved.Category);
            Assert.Equal("Keep the original note unchanged.", preserved.Content);
            Assert.Equal("ملاحظة محفوظة", preserved.ArabicTitle);
            var unpublished = Assert.Single(entries, entry => entry.Title == "Water at the soil line");
            Assert.False(unpublished.IsPublished);
            Assert.Equal("Existing unpublished content must not be overwritten.", unpublished.Content);

            AssertSearchFinds(entries, "mulch");
            AssertSearchFinds(entries, "yellowing");
            AssertSearchFinds(entries, "aphids");
            AssertSearchFinds(entries, "sowing");
            AssertSearchFinds(entries, "label");
            seededCount = entries.Count;
        }

        await SeedData.InitializeAsync(provider);

        using (var scope = provider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var entries = await db.KnowledgeEntries.AsNoTracking().ToListAsync();
            Assert.Equal(seededCount, entries.Count);
            Assert.Equal(entries.Count, entries.Select(entry => $"{entry.Category.Trim()}|{entry.Title.Trim()}").Distinct(StringComparer.OrdinalIgnoreCase).Count());
            Assert.Contains(entries, entry => entry.Title == "My saved safety note" && entry.Content == "Keep the original note unchanged.");
            Assert.Contains(entries, entry => entry.Title == "Water at the soil line" && !entry.IsPublished && entry.Content == "Existing unpublished content must not be overwritten.");
        }
    }

    private static void AssertSearchFinds(IEnumerable<KnowledgeEntry> entries, string term)
    {
        Assert.Contains(entries, entry => entry.IsPublished &&
            (entry.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
             entry.Content.Contains(term, StringComparison.OrdinalIgnoreCase)));
    }
}
