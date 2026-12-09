using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A tax to block from applying to a line item. The tax must be identified by either <c>tax_uid</c> or <c>tax_catalog_object_id</c>, but not both.</summary>
public class OrderLineItemPricingBlocklistsBlockedTax
{
    /// <summary>A unique ID of the <c>BlockedTax</c> within the order.</summary>
    [JsonProperty("uid")]
    public string? Uid { get; set; }

    /// <summary>The <c>uid</c> of the tax that should be blocked. Use this field to block ad hoc taxes. For catalog, taxes use the <c>tax_catalog_object_id</c> field.</summary>
    [JsonProperty("tax_uid")]
    public string? TaxUid { get; set; }

    /// <summary>The <c>catalog_object_id</c> of the tax that should be blocked. Use this field to block catalog taxes. For ad hoc taxes, use the <c>tax_uid</c> field.</summary>
    [JsonProperty("tax_catalog_object_id")]
    public string? TaxCatalogObjectId { get; set; }
}
