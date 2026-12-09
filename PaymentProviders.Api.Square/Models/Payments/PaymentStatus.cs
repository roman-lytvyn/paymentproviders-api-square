namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates whether the payment is APPROVED, PENDING, COMPLETED, CANCELED, or FAILED.</summary>
public static class PaymentStatus
{
    public const string Approved = "APPROVED";

    public const string Pending = "PENDING";

    public const string Completed = "COMPLETED";

    public const string Canceled = "CANCELED";

    public const string Failed = "FAILED";
}
