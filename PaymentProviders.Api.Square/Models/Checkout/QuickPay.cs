using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes an ad hoc item and price to generate a quick pay checkout link. For more information, see Quick Pay Checkout.</summary>
public class QuickPay
{
    /// <summary>The ad hoc item name. In the resulting <c>Order</c>, this name appears as the line item name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The price of the item.</summary>
    [JsonProperty("price_money")]
    public Money? PriceMoney { get; set; }

    /// <summary>The ID of the business location the checkout is associated with.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }
}
