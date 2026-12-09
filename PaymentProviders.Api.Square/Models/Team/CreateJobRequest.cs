using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a CreateJob request.</summary>
public class CreateJobRequest
{
    /// <summary>The job to create. The <c>title</c> field is required and <c>is_tip_eligible</c> defaults to true.</summary>
    [JsonProperty("job")]
    public Job? Job { get; set; }

    /// <summary>A unique identifier for the <c>CreateJob</c> request. Keys can be any valid string, but must be unique for each request. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }
}
