using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents additional data for rules with the <c>SPEND</c> accrual type.</summary>
public class LoyaltyProgramAccrualRuleSpendData
{
    /// <summary>The amount that buyers must spend to earn points. For example, given an "Earn 1 point for every $10 spent" accrual rule, a buyer who spends $105 earns 10 points.</summary>
    [JsonProperty("amount_money")]
    public Money? AmountMoney { get; set; }

    /// <summary>The IDs of any <c>CATEGORY</c> catalog objects that are excluded from points accrual. You can use the BatchRetrieveCatalogObjects endpoint to retrieve information about the excluded categories.</summary>
    [JsonProperty("excluded_category_ids")]
    public List<string>? ExcludedCategoryIds { get; set; }

    /// <summary>The IDs of any <c>ITEM_VARIATION</c> catalog objects that are excluded from points accrual. You can use the BatchRetrieveCatalogObjects endpoint to retrieve information about the excluded item variations.</summary>
    [JsonProperty("excluded_item_variation_ids")]
    public List<string>? ExcludedItemVariationIds { get; set; }

    /// <summary>Indicates how taxes should be treated when calculating the purchase amount used for points accrual. See LoyaltyProgramAccrualRuleTaxMode for possible values</summary>
    /// <seealso cref="LoyaltyProgramAccrualRuleTaxMode"/>
    [JsonProperty("tax_mode")]
    public string? TaxMode { get; set; }
}
