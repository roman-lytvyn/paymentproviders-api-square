using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an input to a call to RetrieveInventoryAdjustmentReason.</summary>
public class RetrieveInventoryAdjustmentReasonRequest
{
    /// <summary>The identifier of the inventory adjustment reason to retrieve.</summary>
    [JsonProperty("reason_id")]
    public InventoryAdjustmentReasonId? ReasonId { get; set; }
}
