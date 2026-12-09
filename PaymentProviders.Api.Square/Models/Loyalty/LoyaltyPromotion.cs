using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a promotion for a loyalty program. Loyalty promotions enable buyers to earn extra points on top of those earned from the base program. A loyalty program can have a maximum of 10 loyalty promotions with an <c>ACTIVE</c> or <c>SCHEDULED</c> status.</summary>
public class LoyaltyPromotion
{
    /// <summary>The Square-assigned ID of the promotion.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The name of the promotion.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The points incentive for the promotion. This field defines whether promotion points are earned by multiplying base program points or by adding a specified number of points.</summary>
    [JsonProperty("incentive")]
    public LoyaltyPromotionIncentive? Incentive { get; set; }

    /// <summary>The scheduling information that defines when purchases can qualify to earn points from an <c>ACTIVE</c> promotion.</summary>
    [JsonProperty("available_time")]
    public LoyaltyPromotionAvailableTimeData? AvailableTime { get; set; }

    /// <summary>The number of times a buyer can earn promotion points during a specified interval. If not specified, buyers can trigger the promotion an unlimited number of times.</summary>
    [JsonProperty("trigger_limit")]
    public LoyaltyPromotionTriggerLimit? TriggerLimit { get; set; }

    /// <summary>The current status of the promotion. See LoyaltyPromotionStatus for possible values</summary>
    /// <seealso cref="LoyaltyPromotionStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The timestamp of when the promotion was created, in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The timestamp of when the promotion was canceled, in RFC 3339 format.</summary>
    [JsonProperty("canceled_at")]
    public string? CanceledAt { get; set; }

    /// <summary>The timestamp when the promotion was last updated, in RFC 3339 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The ID of the loyalty program associated with the promotion.</summary>
    [JsonProperty("loyalty_program_id")]
    public string? LoyaltyProgramId { get; set; }

    /// <summary>The minimum purchase amount required to earn promotion points. If specified, this amount is positive.</summary>
    [JsonProperty("minimum_spend_amount_money")]
    public Money? MinimumSpendAmountMoney { get; set; }

    /// <summary>The IDs of any qualifying <c>ITEM_VARIATION</c> catalog objects. If specified, the purchase must include at least one of these items to qualify for the promotion. This option is valid only if the base loyalty program uses a <c>VISIT</c> or <c>SPEND</c> accrual rule. With <c>SPEND</c> accrual rules, make sure that qualifying promotional items are not excluded. You can specify <c>qualifying_item_variation_ids</c> or <c>qualifying_category_ids</c> for a given promotion, but not both.</summary>
    [JsonProperty("qualifying_item_variation_ids")]
    public List<string>? QualifyingItemVariationIds { get; set; }

    /// <summary>The IDs of any qualifying <c>CATEGORY</c> catalog objects. If specified, the purchase must include at least one item from one of these categories to qualify for the promotion. This option is valid only if the base loyalty program uses a <c>VISIT</c> or <c>SPEND</c> accrual rule. With <c>SPEND</c> accrual rules, make sure that qualifying promotional items are not excluded. You can specify <c>qualifying_category_ids</c> or <c>qualifying_item_variation_ids</c> for a promotion, but not both.</summary>
    [JsonProperty("qualifying_category_ids")]
    public List<string>? QualifyingCategoryIds { get; set; }
}
