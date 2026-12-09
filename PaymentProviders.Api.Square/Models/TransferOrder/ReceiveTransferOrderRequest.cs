using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Request to record receipt of items for a transfer order</summary>
public class ReceiveTransferOrderRequest
{
    /// <summary>A unique key to make this request idempotent</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The receipt details</summary>
    [JsonProperty("receipt")]
    public TransferOrderGoodsReceipt? Receipt { get; set; }

    /// <summary>Version for optimistic concurrency</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }
}
