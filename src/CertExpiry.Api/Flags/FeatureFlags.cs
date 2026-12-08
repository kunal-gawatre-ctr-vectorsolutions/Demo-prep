namespace CertExpiry.Api.Flags;

/// <summary>
/// Feature flags, read from flags.json (section "Flags"). Every flag defaults to false.
/// Each epic adds its work behind its own flag and leaves it off when it merges.
/// </summary>
public sealed class FeatureFlags
{
    /// <summary>E1: learner expiry view on the dashboard.</summary>
    public bool LearnerExpiryView { get; set; }

    /// <summary>E2: admin reminder settings per certification type.</summary>
    public bool AdminReminderSettings { get; set; }

    /// <summary>E3 (stretch): rules that decide which reminders are due. No sending.</summary>
    public bool ReminderRules { get; set; }
}
