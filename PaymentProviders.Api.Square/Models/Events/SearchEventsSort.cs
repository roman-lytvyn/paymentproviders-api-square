using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Criteria to sort events by.</summary>
public class SearchEventsSort
{
    /// <summary>Sort events by event types. See SearchEventsSortField for possible values</summary>
    [JsonProperty("field")]
    public string? Field { get; set; }

    /// <summary>The order to use for sorting the events. See SortOrder for possible values</summary>
    /// <seealso cref="SortOrder"/>
    [JsonProperty("order")]
    public string? Order { get; set; }
}
