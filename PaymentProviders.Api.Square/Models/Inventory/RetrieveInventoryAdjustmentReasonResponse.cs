using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an output from a call to RetrieveInventoryAdjustmentReason.</summary>
public class RetrieveInventoryAdjustmentReasonResponse
{
    /// <summary>Errors encountered when the request fails.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The successfully retrieved inventory adjustment reason. Deleted custom reasons can be retrieved by ID and have <c>is_deleted</c> set to <c>true</c>.</summary>
    [JsonProperty("adjustment_reason")]
    public InventoryAdjustmentReason? AdjustmentReason { get; set; }
}
