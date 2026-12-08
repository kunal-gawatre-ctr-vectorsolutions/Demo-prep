using System.Net;
using System.Net.Http.Json;
using CertExpiry.Api.Data;
using CertExpiry.Api.Flags;
using CertExpiry.Api.Time;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace CertExpiry.Api.Tests;

/// <summary>
/// Checks that the skeleton works before the dry run starts. Epic tests go in their own files.
/// </summary>
public class SkeletonTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Health_returns_ok()
    {
        var response = await factory.CreateClient().GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Me_without_user_header_is_unauthorized()
    {
        var response = await factory.CreateClient().GetAsync("/api/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_returns_the_seed_user_named_in_the_header()
    {
        var me = await factory.CreateClientAs(SeedData.UserIds.LearnerAsha)
            .GetFromJsonAsync<UserDto>("/api/me");

        Assert.NotNull(me);
        Assert.Equal("Asha Learner", me.Name);
        Assert.Equal("Learner", me.Role);
        Assert.Equal(SeedData.UserIds.Manager, me.ManagerId);
    }

    [Fact]
    public async Task Me_treats_a_deactivated_user_as_signed_out()
    {
        var response = await factory.CreateClientAs(SeedData.UserIds.LearnerCarl).GetAsync("/api/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Every_feature_flag_is_off_by_default()
    {
        var flags = await factory.CreateClient().GetFromJsonAsync<FeatureFlags>("/api/flags");

        Assert.NotNull(flags);
        Assert.False(flags.LearnerExpiryView);
        Assert.False(flags.AdminReminderSettings);
        Assert.False(flags.ReminderRules);
    }

    [Fact]
    public async Task Seed_places_Ashas_certifications_at_the_expected_offsets()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var today = OrgClock.Today(factory.Time, SeedData.OrgTimeZoneId);

        var expiries = await db.Certifications
            .Where(c => c.UserId == SeedData.UserIds.LearnerAsha)
            .Select(c => new { c.CertificationTypeId, c.ExpiresOn })
            .ToListAsync();

        Assert.Contains(expiries, c => c.CertificationTypeId == SeedData.TypeIds.Forklift && c.ExpiresOn == today.AddDays(5));
        Assert.Contains(expiries, c => c.CertificationTypeId == SeedData.TypeIds.FirstAid && c.ExpiresOn == today.AddDays(25));
        Assert.Contains(expiries, c => c.CertificationTypeId == SeedData.TypeIds.Osha10 && c.ExpiresOn == today.AddDays(80));
        Assert.Contains(expiries, c => c.CertificationTypeId == SeedData.TypeIds.ConfinedSpace && c.ExpiresOn == today.AddDays(-10));
        Assert.Contains(expiries, c => c.CertificationTypeId == SeedData.TypeIds.Hazmat && c.ExpiresOn == null);
        Assert.Equal(2, expiries.Count(c => c.CertificationTypeId == SeedData.TypeIds.FirstAid));
    }

    [Fact]
    public void OrgClock_counts_today_in_the_organizations_time_zone()
    {
        // 02:00 UTC on 9 December is still 8 December in New York.
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 9, 2, 0, 0, TimeSpan.Zero));

        Assert.Equal(new DateOnly(2026, 12, 8), OrgClock.Today(time, "America/New_York"));
        Assert.Equal(new DateOnly(2026, 12, 9), OrgClock.Today(time, "UTC"));
    }
}
