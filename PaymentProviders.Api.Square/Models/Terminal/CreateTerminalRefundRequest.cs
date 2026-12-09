using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CreateTerminalRefundRequest
{
    /// <summary>A unique string that identifies this <c>CreateRefund</c> request. Keys can be any valid string but must be unique for every <c>CreateRefund</c> request. See Idempotency keys for more information.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The refund to create.</summary>
    [JsonProperty("refund")]
    public TerminalRefund? Refund { get; set; }
}
