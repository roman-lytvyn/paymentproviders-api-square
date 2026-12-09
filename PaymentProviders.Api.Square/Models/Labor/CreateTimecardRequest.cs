using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a request to create a <c>Timecard</c>.</summary>
public class CreateTimecardRequest
{
    /// <summary>A unique string value to ensure the idempotency of the operation.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The <c>Timecard</c> to be created.</summary>
    [JsonProperty("timecard")]
    public Timecard? Timecard { get; set; }
}
