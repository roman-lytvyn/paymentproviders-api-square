namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates whether this is a line-item or order-level apportioned service charge.</summary>
public static class OrderServiceChargeScope
{
    public const string OtherServiceChargeScope = "OTHER_SERVICE_CHARGE_SCOPE";

    public const string LineItem = "LINE_ITEM";

    public const string Order = "ORDER";
}
