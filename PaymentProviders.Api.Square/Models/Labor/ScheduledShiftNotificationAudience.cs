namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates whether Square sends an email notification to team members when a scheduled shift is published and which team members receive the notification.</summary>
public static class ScheduledShiftNotificationAudience
{
    public const string All = "ALL";

    public const string Affected = "AFFECTED";

    public const string None = "NONE";
}
