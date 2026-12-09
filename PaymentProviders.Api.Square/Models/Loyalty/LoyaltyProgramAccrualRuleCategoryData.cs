using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents additional data for rules with the <c>CATEGORY</c> accrual type.</summary>
public class LoyaltyProgramAccrualRuleCategoryData
{
    /// <summary>The ID of the <c>CATEGORY</c> catalog object that buyers can purchase to earn points.</summary>
    [JsonProperty("category_id")]
    public string? CategoryId { get; set; }
}
