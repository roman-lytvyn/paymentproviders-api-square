using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A filter based on order <c>source</c> information.</summary>
public class SearchOrdersSourceFilter
{
    /// <summary>Filters by the Source <c>name</c>. The filter returns any orders with a <c>source.name</c> that matches any of the listed source names. Max: 10 source names.</summary>
    [JsonProperty("source_names")]
    public List<string>? SourceNames { get; set; }
}
