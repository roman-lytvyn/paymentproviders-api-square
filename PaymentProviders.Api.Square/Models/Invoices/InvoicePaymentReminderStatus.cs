namespace PaymentProviders.Api.Square.Models;

/// <summary>The status of a payment request reminder.</summary>
public static class InvoicePaymentReminderStatus
{
    public const string Pending = "PENDING";

    public const string NotApplicable = "NOT_APPLICABLE";

    public const string Sent = "SENT";
}
