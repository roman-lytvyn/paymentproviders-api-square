using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Filter based on order fulfillment information.</summary>
public class SearchOrdersFulfillmentFilter
{
    /// <summary>A list of fulfillment types to filter for. The list returns orders if any of its fulfillments match any of the fulfillment types listed in this field. See FulfillmentType for possible values</summary>
    /// <seealso cref="FulfillmentType"/>
    [JsonProperty("fulfillment_types")]
    public List<string>? FulfillmentTypes { get; set; }

    /// <summary>A list of fulfillment states to filter for. The list returns orders if any of its fulfillments match any of the fulfillment states listed in this field. See FulfillmentState for possible values</summary>
    /// <seealso cref="FulfillmentState"/>
    [JsonProperty("fulfillment_states")]
    public List<string>? FulfillmentStates { get; set; }
}
