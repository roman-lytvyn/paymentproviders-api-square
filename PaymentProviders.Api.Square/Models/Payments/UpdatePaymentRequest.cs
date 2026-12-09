using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes a request to update a payment using UpdatePayment.</summary>
public class UpdatePaymentRequest
{
    /// <summary>The updated <c>Payment</c> object.</summary>
    [JsonProperty("payment")]
    public Payment? Payment { get; set; }

    /// <summary>A unique string that identifies this <c>UpdatePayment</c> request. Keys can be any valid string but must be unique for every <c>UpdatePayment</c> request. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }
}
