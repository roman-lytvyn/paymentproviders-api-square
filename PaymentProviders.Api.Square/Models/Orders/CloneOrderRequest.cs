using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in requests to the CloneOrder endpoint.</summary>
public class CloneOrderRequest
{
    /// <summary>The ID of the order to clone.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    /// <summary>An optional order version for concurrency protection. If a version is provided, it must match the latest stored version of the order to clone. If a version is not provided, the API clones the latest version.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }

    /// <summary>A value you specify that uniquely identifies this clone request. If you are unsure whether a particular order was cloned successfully, you can reattempt the call with the same idempotency key without worrying about creating duplicate cloned orders. The originally cloned order is returned. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }
}
