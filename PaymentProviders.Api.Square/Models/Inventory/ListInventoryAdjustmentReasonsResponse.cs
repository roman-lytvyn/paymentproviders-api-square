using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an output from a call to ListInventoryAdjustmentReasons.</summary>
public class ListInventoryAdjustmentReasonsResponse
{
    /// <summary>Errors encountered when the request fails.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The standard, system-generated, and custom inventory adjustment reasons available to the seller.</summary>
    [JsonProperty("adjustment_reasons")]
    public List<InventoryAdjustmentReason>? AdjustmentReasons { get; set; }
}
