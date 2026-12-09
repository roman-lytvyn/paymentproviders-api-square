using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Contains query criteria for the search.</summary>
public class SearchEventsQuery
{
    /// <summary>Criteria to filter events by.</summary>
    [JsonProperty("filter")]
    public SearchEventsFilter? Filter { get; set; }

    /// <summary>Criteria to sort events by.</summary>
    [JsonProperty("sort")]
    public SearchEventsSort? Sort { get; set; }
}
