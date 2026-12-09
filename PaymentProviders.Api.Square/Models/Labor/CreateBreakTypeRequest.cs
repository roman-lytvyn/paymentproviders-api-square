using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A request to create a new <c>BreakType</c>.</summary>
public class CreateBreakTypeRequest
{
    /// <summary>A unique string value to ensure the idempotency of the operation.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The <c>BreakType</c> to be created.</summary>
    [JsonProperty("break_type")]
    public BreakType? BreakType { get; set; }
}
