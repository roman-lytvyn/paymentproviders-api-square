using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Request to create a new transfer order.</summary>
public class CreateTransferOrderRequest
{
    /// <summary>A unique string that identifies this CreateTransferOrder request. Keys can be any valid string but must be unique for every CreateTransferOrder request.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The transfer order to create</summary>
    [JsonProperty("transfer_order")]
    public CreateTransferOrderData? TransferOrder { get; set; }
}
