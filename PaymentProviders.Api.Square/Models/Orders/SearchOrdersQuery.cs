using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Contains query criteria for the search.</summary>
public class SearchOrdersQuery
{
    /// <summary>Criteria to filter results by.</summary>
    [JsonProperty("filter")]
    public SearchOrdersFilter? Filter { get; set; }

    /// <summary>Criteria to sort results by.</summary>
    [JsonProperty("sort")]
    public SearchOrdersSort? Sort { get; set; }
}
