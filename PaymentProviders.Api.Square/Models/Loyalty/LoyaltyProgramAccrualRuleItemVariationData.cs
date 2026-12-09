using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents additional data for rules with the <c>ITEM_VARIATION</c> accrual type.</summary>
public class LoyaltyProgramAccrualRuleItemVariationData
{
    /// <summary>The ID of the <c>ITEM_VARIATION</c> catalog object that buyers can purchase to earn points.</summary>
    [JsonProperty("item_variation_id")]
    public string? ItemVariationId { get; set; }
}
