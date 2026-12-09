namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates where to render a custom field on the Square-hosted invoice page and in emailed or PDF copies of the invoice.</summary>
public static class InvoiceCustomFieldPlacement
{
    public const string AboveLineItems = "ABOVE_LINE_ITEMS";

    public const string BelowLineItems = "BELOW_LINE_ITEMS";
}
