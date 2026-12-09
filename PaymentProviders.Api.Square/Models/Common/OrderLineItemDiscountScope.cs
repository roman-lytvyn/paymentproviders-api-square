namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates whether this is a line-item or order-level discount.</summary>
public static class OrderLineItemDiscountScope
{
    public const string OtherDiscountScope = "OTHER_DISCOUNT_SCOPE";

    public const string LineItem = "LINE_ITEM";

    public const string Order = "ORDER";
}
