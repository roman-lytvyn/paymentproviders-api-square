namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates a refund's current status.</summary>
public static class RefundStatus
{
    public const string Pending = "PENDING";

    public const string Approved = "APPROVED";

    public const string Rejected = "REJECTED";

    public const string Failed = "FAILED";
}
