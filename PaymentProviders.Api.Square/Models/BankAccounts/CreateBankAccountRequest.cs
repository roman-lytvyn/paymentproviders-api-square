using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Request object for linking a bank account to a Square account</summary>
public class CreateBankAccountRequest
{
    /// <summary>Unique ID. For more information, see the Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The ID of the source that represents the bank account information to be stored. This field accepts the payment token created by WebSDK</summary>
    [JsonProperty("source_id")]
    public string? SourceId { get; set; }

    /// <summary>The ID of the customer associated with the bank account to be stored.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }
}
