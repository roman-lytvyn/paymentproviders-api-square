namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines valid values for the <c>field</c> sort setting in a SearchScheduledShifts request.</summary>
public static class ScheduledShiftSortField
{
    public const string StartAt = "START_AT";

    public const string EndAt = "END_AT";

    public const string CreatedAt = "CREATED_AT";

    public const string UpdatedAt = "UPDATED_AT";
}
