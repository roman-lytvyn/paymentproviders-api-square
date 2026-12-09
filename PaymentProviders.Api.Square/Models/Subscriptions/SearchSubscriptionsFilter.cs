using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a set of query expressions (filters) to narrow the scope of targeted subscriptions returned by the SearchSubscriptions endpoint.</summary>
public class SearchSubscriptionsFilter
{
    /// <summary>A filter to select subscriptions based on the subscribing customer IDs.</summary>
    [JsonProperty("customer_ids")]
    public List<string>? CustomerIds { get; set; }

    /// <summary>A filter to select subscriptions based on the location.</summary>
    [JsonProperty("location_ids")]
    public List<string>? LocationIds { get; set; }

    /// <summary>A filter to select subscriptions based on the source application.</summary>
    [JsonProperty("source_names")]
    public List<string>? SourceNames { get; set; }
}
