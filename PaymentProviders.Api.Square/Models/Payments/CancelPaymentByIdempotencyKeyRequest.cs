using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes a request to cancel a payment using CancelPaymentByIdempotencyKey.</summary>
public class CancelPaymentByIdempotencyKeyRequest
{
    /// <summary>The <c>idempotency_key</c> identifying the payment to be canceled.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }
}
