using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class RetrieveInventoryAdjustmentResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The requested InventoryAdjustment.</summary>
    [JsonProperty("adjustment")]
    public InventoryAdjustment? Adjustment { get; set; }
}
