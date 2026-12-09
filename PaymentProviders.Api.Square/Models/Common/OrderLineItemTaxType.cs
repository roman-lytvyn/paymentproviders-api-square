namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates how the tax is applied to the associated line item or order.</summary>
public static class OrderLineItemTaxType
{
    public const string UnknownTax = "UNKNOWN_TAX";

    public const string Additive = "ADDITIVE";

    public const string Inclusive = "INCLUSIVE";
}
