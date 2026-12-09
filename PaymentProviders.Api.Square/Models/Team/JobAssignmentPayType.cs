namespace PaymentProviders.Api.Square.Models;

/// <summary>Enumerates the possible pay types that a job can be assigned.</summary>
public static class JobAssignmentPayType
{
    public const string None = "NONE";

    public const string Hourly = "HOURLY";

    public const string Salary = "SALARY";
}
