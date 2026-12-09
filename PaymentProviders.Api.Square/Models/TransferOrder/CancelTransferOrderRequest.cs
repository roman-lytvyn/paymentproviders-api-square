using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Request to cancel a transfer order, marking any unreceived quantities as canceled</summary>
public class CancelTransferOrderRequest
{
    /// <summary>A unique string that identifies this UpdateTransferOrder request. Keys can be any valid string but must be unique for every UpdateTransferOrder request.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>Version for optimistic concurrency</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }
}
