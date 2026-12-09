using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an input to a call to CreateInventoryAdjustmentReason.</summary>
public class CreateInventoryAdjustmentReasonRequest
{
    /// <summary>A client-supplied, universally unique identifier to make this CreateInventoryAdjustmentReason request idempotent.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The custom inventory adjustment reason to create. Only custom adjustment reasons can be created.</summary>
    [JsonProperty("adjustment_reason")]
    public InventoryAdjustmentReason? AdjustmentReason { get; set; }
}
