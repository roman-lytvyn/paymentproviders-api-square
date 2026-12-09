using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A filter to select customers based on exact or fuzzy matching of customer attributes against a specified query. Depending on the customer attributes, the filter can be case-sensitive. This filter can be exact or fuzzy, but it cannot be both.</summary>
public class CustomerTextFilter
{
    /// <summary>Use the exact filter to select customers whose attributes match exactly the specified query.</summary>
    [JsonProperty("exact")]
    public string? Exact { get; set; }

    /// <summary>Use the fuzzy filter to select customers whose attributes match the specified query in a fuzzy manner. When the fuzzy option is used, search queries are tokenized, and then each query token must be matched somewhere in the searched attribute. For single token queries, this is effectively the same behavior as a partial match operation.</summary>
    [JsonProperty("fuzzy")]
    public string? Fuzzy { get; set; }
}
