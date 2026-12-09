using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Filter criteria for searching transfer orders</summary>
public class TransferOrderFilter
{
    /// <summary>Filter by source location IDs</summary>
    [JsonProperty("source_location_ids")]
    public List<string>? SourceLocationIds { get; set; }

    /// <summary>Filter by destination location IDs</summary>
    [JsonProperty("destination_location_ids")]
    public List<string>? DestinationLocationIds { get; set; }

    /// <summary>Filter by order statuses See TransferOrderStatus for possible values</summary>
    /// <seealso cref="TransferOrderStatus"/>
    [JsonProperty("statuses")]
    public List<string>? Statuses { get; set; }
}
