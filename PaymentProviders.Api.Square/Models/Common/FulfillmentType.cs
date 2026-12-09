namespace PaymentProviders.Api.Square.Models;

/// <summary>The type of fulfillment.</summary>
public static class FulfillmentType
{
    public const string Pickup = "PICKUP";

    public const string Shipment = "SHIPMENT";

    public const string Delivery = "DELIVERY";

    public const string InStore = "IN_STORE";
}
