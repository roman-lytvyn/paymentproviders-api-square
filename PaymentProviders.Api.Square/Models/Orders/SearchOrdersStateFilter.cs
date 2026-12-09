using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Filter by the current order <c>state</c>.</summary>
public class SearchOrdersStateFilter
{
    /// <summary>States to filter for. See OrderState for possible values</summary>
    /// <seealso cref="OrderState"/>
    [JsonProperty("states")]
    public List<string>? States { get; set; }
}
