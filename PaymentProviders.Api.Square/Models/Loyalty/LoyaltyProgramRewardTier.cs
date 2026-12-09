using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a reward tier in a loyalty program. A reward tier defines how buyers can redeem points for a reward, such as the number of points required and the value and scope of the discount. A loyalty program can offer multiple reward tiers.</summary>
public class LoyaltyProgramRewardTier
{
    /// <summary>The Square-assigned ID of the reward tier.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The points exchanged for the reward tier.</summary>
    [JsonProperty("points")]
    public long? Points { get; set; }

    /// <summary>The name of the reward tier.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The timestamp when the reward tier was created, in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>A reference to the specific version of a <c>PRICING_RULE</c> catalog object that contains information about the reward tier discount. Use <c>object_id</c> and <c>catalog_version</c> with the RetrieveCatalogObject endpoint to get discount details. Make sure to set <c>include_related_objects</c> to true in the request to retrieve all catalog objects that define the discount. For more information, see Getting discount details for a reward tier.</summary>
    [JsonProperty("pricing_rule_reference")]
    public CatalogObjectReference? PricingRuleReference { get; set; }
}
