namespace PaymentProviders.Api.Square.Models;

/// <summary>Payout status types</summary>
public static class PayoutStatus
{
    public const string Sent = "SENT";

    public const string Failed = "FAILED";

    public const string Paid = "PAID";
}
