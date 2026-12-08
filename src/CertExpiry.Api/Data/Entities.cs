namespace CertExpiry.Api.Data;

public enum Role
{
    Learner,
    Manager,
    TrainingAdmin
}

public class Organization
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    /// <summary>IANA time zone ID, for example "America/New_York". "Days left" is counted in this zone.</summary>
    public string TimeZoneId { get; set; } = "UTC";

    public List<User> Users { get; set; } = new();
    public List<CertificationType> CertificationTypes { get; set; } = new();
}

public class User
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public Role Role { get; set; }

    /// <summary>Direct manager. Null means "no manager on record" (an open PRD edge case).</summary>
    public int? ManagerId { get; set; }
    public User? Manager { get; set; }
    public List<User> DirectReports { get; set; } = new();

    public bool IsActive { get; set; } = true;
    public List<Certification> Certifications { get; set; } = new();
}

public class CertificationType
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;
    public string Name { get; set; } = "";

    /// <summary>Link to the renewal course. Null is the "no linked renewal course" edge case.</summary>
    public string? RenewalCourseUrl { get; set; }

    public List<Certification> Certifications { get; set; } = new();
}

/// <summary>
/// One certification a learner holds. Earlier records of the same type for the same
/// learner are its renewal history.
/// </summary>
public class Certification
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int CertificationTypeId { get; set; }
    public CertificationType CertificationType { get; set; } = null!;
    public DateOnly IssuedOn { get; set; }

    /// <summary>Null is a "suspect" record (missing expiry date).</summary>
    public DateOnly? ExpiresOn { get; set; }
}
