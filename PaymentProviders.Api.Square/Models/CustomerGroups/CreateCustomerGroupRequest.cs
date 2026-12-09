using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the body parameters that can be included in a request to the CreateCustomerGroup endpoint.</summary>
public class CreateCustomerGroupRequest
{
    /// <summary>The idempotency key for the request. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The customer group to create.</summary>
    [JsonProperty("group")]
    public CustomerGroup? Group { get; set; }
}
