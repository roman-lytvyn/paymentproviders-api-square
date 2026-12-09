using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a Quick Amount in the Catalog.</summary>
public class CatalogQuickAmount
{
    /// <summary>Represents the type of the Quick Amount. See CatalogQuickAmountType for possible values</summary>
    /// <seealso cref="CatalogQuickAmountType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Represents the actual amount of the Quick Amount with Money type.</summary>
    [JsonProperty("amount")]
    public Money? Amount { get; set; }

    /// <summary>Describes the ranking of the Quick Amount provided by machine learning model, in the range [0, 100]. MANUAL type amount will always have score = 100.</summary>
    [JsonProperty("score")]
    public long? Score { get; set; }

    /// <summary>The order in which this Quick Amount should be displayed.</summary>
    [JsonProperty("ordinal")]
    public long? Ordinal { get; set; }
}
