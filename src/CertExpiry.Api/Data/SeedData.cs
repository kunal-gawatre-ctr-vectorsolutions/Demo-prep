using CertExpiry.Api.Time;

namespace CertExpiry.Api.Data;

/// <summary>
/// Seed data for the dry run. Dates are relative to "today" in the organization's time
/// zone, so the scenarios stay valid whichever day you run them.
/// </summary>
public static class SeedData
{
    public const string OrgTimeZoneId = "America/New_York";

    public static class UserIds
    {
        public const int TrainingAdmin = 1;  // Tom
        public const int Manager = 2;        // Maria, manager of Asha, Ben and Carl
        public const int LearnerAsha = 3;    // has every expiry scenario
        public const int LearnerBen = 4;     // nothing expiring within 90 days
        public const int LearnerDev = 5;     // no manager on record
        public const int LearnerCarl = 6;    // deactivated
    }

    public static class TypeIds
    {
        public const int Forklift = 1;
        public const int FirstAid = 2;
        public const int Osha10 = 3;
        public const int ConfinedSpace = 4;
        public const int LadderSafety = 5;   // no linked renewal course
        public const int Hazmat = 6;
    }

    public static void Apply(AppDbContext db, TimeProvider time)
    {
        if (db.Organizations.Any())
        {
            return;
        }

        var org = new Organization { Id = 1, Name = "Acme Demo Co", TimeZoneId = OrgTimeZoneId };
        var today = OrgClock.Today(time, org.TimeZoneId);

        var forklift = NewType(TypeIds.Forklift, "Forklift Operator", "https://learn.acme.test/courses/forklift-renewal");
        var firstAid = NewType(TypeIds.FirstAid, "First Aid", "https://learn.acme.test/courses/first-aid-renewal");
        var osha10 = NewType(TypeIds.Osha10, "OSHA 10", "https://learn.acme.test/courses/osha-10-renewal");
        var confinedSpace = NewType(TypeIds.ConfinedSpace, "Confined Space Entry", "https://learn.acme.test/courses/confined-space-renewal");
        var ladderSafety = NewType(TypeIds.LadderSafety, "Ladder Safety", renewalCourseUrl: null);
        var hazmat = NewType(TypeIds.Hazmat, "Hazmat Awareness", "https://learn.acme.test/courses/hazmat-renewal");
        org.CertificationTypes.AddRange(new[] { forklift, firstAid, osha10, confinedSpace, ladderSafety, hazmat });

        var tom = NewUser(UserIds.TrainingAdmin, "Tom Admin", Role.TrainingAdmin, manager: null);
        var maria = NewUser(UserIds.Manager, "Maria Manager", Role.Manager, manager: null);
        var asha = NewUser(UserIds.LearnerAsha, "Asha Learner", Role.Learner, manager: maria);
        var ben = NewUser(UserIds.LearnerBen, "Ben Learner", Role.Learner, manager: maria);
        var dev = NewUser(UserIds.LearnerDev, "Dev Learner", Role.Learner, manager: null);
        var carl = NewUser(UserIds.LearnerCarl, "Carl Learner", Role.Learner, manager: maria);
        carl.IsActive = false;

        // Asha: one record per scenario.
        asha.Certifications.AddRange(new[]
        {
            NewCert(forklift, expiresOn: today.AddDays(5), validYears: 1),                     // critical
            NewCert(firstAid, expiresOn: today.AddDays(25), validYears: 2),                    // warning
            NewCert(firstAid, expiresOn: today.AddDays(25).AddYears(-2), validYears: 2),       // renewal history
            NewCert(osha10, expiresOn: today.AddDays(80), validYears: 5),                      // within 90 days
            NewCert(confinedSpace, expiresOn: today.AddDays(-10), validYears: 1),              // lapsed
            NewCert(ladderSafety, expiresOn: today.AddDays(40), validYears: 2),                // no renewal course
            new Certification { CertificationType = hazmat, IssuedOn = today.AddYears(-1), ExpiresOn = null }, // suspect: no expiry date
        });

        ben.Certifications.Add(NewCert(forklift, expiresOn: today.AddDays(200), validYears: 1));
        dev.Certifications.Add(NewCert(firstAid, expiresOn: today.AddDays(15), validYears: 2));
        carl.Certifications.Add(NewCert(forklift, expiresOn: today.AddDays(20), validYears: 1));

        org.Users.AddRange(new[] { tom, maria, asha, ben, dev, carl });

        db.Organizations.Add(org);
        db.SaveChanges();
    }

    private static CertificationType NewType(int id, string name, string? renewalCourseUrl) =>
        new() { Id = id, Name = name, RenewalCourseUrl = renewalCourseUrl };

    private static User NewUser(int id, string name, Role role, User? manager) => new()
    {
        Id = id,
        Name = name,
        Email = $"{name.Split(' ')[0].ToLowerInvariant()}@acme.test",
        Role = role,
        Manager = manager,
    };

    private static Certification NewCert(CertificationType type, DateOnly expiresOn, int validYears) => new()
    {
        CertificationType = type,
        IssuedOn = expiresOn.AddYears(-validYears),
        ExpiresOn = expiresOn,
    };
}
