using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Pricing options for an order. The options affect how the order's price is calculated. They can be used, for example, to apply automatic price adjustments that are based on preconfigured pricing rules.</summary>
public class OrderPricingOptions
{
    /// <summary>The option to determine whether pricing rule-based discounts are automatically applied to an order.</summary>
    [JsonProperty("auto_apply_discounts")]
    public bool? AutoApplyDiscounts { get; set; }

    /// <summary>The option to determine whether rule-based taxes are automatically applied to an order when the criteria of the corresponding rules are met.</summary>
    [JsonProperty("auto_apply_taxes")]
    public bool? AutoApplyTaxes { get; set; }
}
