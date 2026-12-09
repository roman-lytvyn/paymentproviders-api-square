using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an output from a call to RestoreInventoryAdjustmentReason.</summary>
public class RestoreInventoryAdjustmentReasonResponse
{
    /// <summary>Errors encountered when the request fails.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The successfully restored inventory adjustment reason.</summary>
    [JsonProperty("adjustment_reason")]
    public InventoryAdjustmentReason? AdjustmentReason { get; set; }
}
