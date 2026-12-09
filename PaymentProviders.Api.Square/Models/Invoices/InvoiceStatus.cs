namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates the status of an invoice.</summary>
public static class InvoiceStatus
{
    public const string Draft = "DRAFT";

    public const string Unpaid = "UNPAID";

    public const string Scheduled = "SCHEDULED";

    public const string PartiallyPaid = "PARTIALLY_PAID";

    public const string Paid = "PAID";

    public const string PartiallyRefunded = "PARTIALLY_REFUNDED";

    public const string Refunded = "REFUNDED";

    public const string Canceled = "CANCELED";

    public const string Failed = "FAILED";

    public const string PaymentPending = "PAYMENT_PENDING";
}
