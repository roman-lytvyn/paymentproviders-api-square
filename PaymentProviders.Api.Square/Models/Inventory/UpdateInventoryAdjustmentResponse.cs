using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class UpdateInventoryAdjustmentResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The newly updated adjustment.</summary>
    [JsonProperty("adjustment")]
    public InventoryAdjustment? Adjustment { get; set; }
}
