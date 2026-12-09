namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates how Square delivers the invoice to the customer.</summary>
public static class InvoiceDeliveryMethod
{
    public const string Email = "EMAIL";

    public const string ShareManually = "SHARE_MANUALLY";

    public const string Sms = "SMS";
}
