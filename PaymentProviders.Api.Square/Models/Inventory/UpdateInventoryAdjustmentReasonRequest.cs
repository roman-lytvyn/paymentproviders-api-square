using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an input to a call to UpdateInventoryAdjustmentReason.</summary>
public class UpdateInventoryAdjustmentReasonRequest
{
    /// <summary>The identifier of the custom inventory adjustment reason to update.</summary>
    [JsonProperty("reason_id")]
    public InventoryAdjustmentReasonId? ReasonId { get; set; }

    /// <summary>The requested custom inventory adjustment reason update. Only the <c>name</c> field can be updated. Deleted custom reasons cannot be updated. To restore a deleted custom reason, call RestoreInventoryAdjustmentReason.</summary>
    [JsonProperty("adjustment_reason")]
    public InventoryAdjustmentReason? AdjustmentReason { get; set; }
}
