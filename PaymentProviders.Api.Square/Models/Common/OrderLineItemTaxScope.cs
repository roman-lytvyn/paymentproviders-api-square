namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates whether this is a line-item or order-level tax.</summary>
public static class OrderLineItemTaxScope
{
    public const string OtherTaxScope = "OTHER_TAX_SCOPE";

    public const string LineItem = "LINE_ITEM";

    public const string Order = "ORDER";
}
