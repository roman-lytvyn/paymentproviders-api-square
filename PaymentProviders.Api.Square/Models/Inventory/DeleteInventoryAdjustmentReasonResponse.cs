using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an output from a call to DeleteInventoryAdjustmentReason.</summary>
public class DeleteInventoryAdjustmentReasonResponse
{
    /// <summary>Errors encountered when the request fails.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The successfully soft-deleted inventory adjustment reason.</summary>
    [JsonProperty("adjustment_reason")]
    public InventoryAdjustmentReason? AdjustmentReason { get; set; }
}
