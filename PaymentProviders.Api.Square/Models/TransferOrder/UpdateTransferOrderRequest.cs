using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Request to update a transfer order</summary>
public class UpdateTransferOrderRequest
{
    /// <summary>A unique string that identifies this UpdateTransferOrder request. Keys must contain only alphanumeric characters, dashes and underscores</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The transfer order updates to apply</summary>
    [JsonProperty("transfer_order")]
    public UpdateTransferOrderData? TransferOrder { get; set; }

    /// <summary>Version for optimistic concurrency</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }
}
