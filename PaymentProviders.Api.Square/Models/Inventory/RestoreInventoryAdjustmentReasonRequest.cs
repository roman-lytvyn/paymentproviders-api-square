using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an input to a call to RestoreInventoryAdjustmentReason.</summary>
public class RestoreInventoryAdjustmentReasonRequest
{
    /// <summary>The identifier of the soft-deleted custom inventory adjustment reason to restore.</summary>
    [JsonProperty("reason_id")]
    public InventoryAdjustmentReasonId? ReasonId { get; set; }
}
