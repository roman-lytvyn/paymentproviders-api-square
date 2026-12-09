using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A discount to block from applying to a line item. The discount must be identified by either <c>discount_uid</c> or <c>discount_catalog_object_id</c>, but not both.</summary>
public class OrderLineItemPricingBlocklistsBlockedDiscount
{
    /// <summary>A unique ID of the <c>BlockedDiscount</c> within the order.</summary>
    [JsonProperty("uid")]
    public string? Uid { get; set; }

    /// <summary>The <c>uid</c> of the discount that should be blocked. Use this field to block ad hoc discounts. For catalog discounts, use the <c>discount_catalog_object_id</c> field.</summary>
    [JsonProperty("discount_uid")]
    public string? DiscountUid { get; set; }

    /// <summary>The <c>catalog_object_id</c> of the discount that should be blocked. Use this field to block catalog discounts. For ad hoc discounts, use the <c>discount_uid</c> field.</summary>
    [JsonProperty("discount_catalog_object_id")]
    public string? DiscountCatalogObjectId { get; set; }
}
