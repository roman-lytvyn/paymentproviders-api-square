using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a query, consisting of specified query expressions, used to search for subscriptions.</summary>
public class SearchSubscriptionsQuery
{
    /// <summary>A list of query expressions.</summary>
    [JsonProperty("filter")]
    public SearchSubscriptionsFilter? Filter { get; set; }
}
