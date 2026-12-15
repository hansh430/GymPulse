namespace GymPulse.Application.Settings;

public class GymSettings
{
    public const string SectionName = "GymSettings";

    public string GymName { get; set; } = string.Empty;

    public string Currency { get; set; } = "INR";

    public int MembershipExpiryReminderDays { get; set; } = 7;
}