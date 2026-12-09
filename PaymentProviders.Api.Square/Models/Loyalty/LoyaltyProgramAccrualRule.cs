using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an accrual rule, which defines how buyers can earn points from the base loyalty program.</summary>
public class LoyaltyProgramAccrualRule
{
    /// <summary>The type of the accrual rule that defines how buyers can earn points. See LoyaltyProgramAccrualRuleType for possible values</summary>
    /// <seealso cref="LoyaltyProgramAccrualRuleType"/>
    [JsonProperty("accrual_type")]
    public string? AccrualType { get; set; }

    /// <summary>The number of points that buyers earn based on the <c>accrual_type</c>.</summary>
    [JsonProperty("points")]
    public long? Points { get; set; }

    /// <summary>Additional data for rules with the <c>VISIT</c> accrual type.</summary>
    [JsonProperty("visit_data")]
    public LoyaltyProgramAccrualRuleVisitData? VisitData { get; set; }

    /// <summary>Additional data for rules with the <c>SPEND</c> accrual type.</summary>
    [JsonProperty("spend_data")]
    public LoyaltyProgramAccrualRuleSpendData? SpendData { get; set; }

    /// <summary>Additional data for rules with the <c>ITEM_VARIATION</c> accrual type.</summary>
    [JsonProperty("item_variation_data")]
    public LoyaltyProgramAccrualRuleItemVariationData? ItemVariationData { get; set; }

    /// <summary>Additional data for rules with the <c>CATEGORY</c> accrual type.</summary>
    [JsonProperty("category_data")]
    public LoyaltyProgramAccrualRuleCategoryData? CategoryData { get; set; }
}
