using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an input to a call to DeleteInventoryAdjustmentReason.</summary>
public class DeleteInventoryAdjustmentReasonRequest
{
    /// <summary>The identifier of the custom inventory adjustment reason to soft delete.</summary>
    [JsonProperty("reason_id")]
    public InventoryAdjustmentReasonId? ReasonId { get; set; }
}
