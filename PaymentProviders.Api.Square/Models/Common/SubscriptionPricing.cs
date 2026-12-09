using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes the pricing for the subscription.</summary>
public class SubscriptionPricing
{
    /// <summary>RELATIVE or STATIC See SubscriptionPricingType for possible values</summary>
    /// <seealso cref="SubscriptionPricingType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The ids of the discount catalog objects</summary>
    [JsonProperty("discount_ids")]
    public List<string>? DiscountIds { get; set; }

    /// <summary>The price of the subscription, if STATIC</summary>
    [JsonProperty("price_money")]
    public Money? PriceMoney { get; set; }
}
