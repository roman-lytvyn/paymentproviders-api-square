using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The payment the cardholder disputed.</summary>
public class DisputedPayment
{
    /// <summary>Square-generated unique ID of the payment being disputed.</summary>
    [JsonProperty("payment_id")]
    public string? PaymentId { get; set; }
}
