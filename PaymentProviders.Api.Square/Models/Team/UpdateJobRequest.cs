using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an UpdateJob request.</summary>
public class UpdateJobRequest
{
    /// <summary>The job with the updated fields, either <c>title</c>, <c>is_tip_eligible</c>, or both. Only changed fields need to be included in the request. Optionally include <c>version</c> to enable optimistic concurrency control.</summary>
    [JsonProperty("job")]
    public Job? Job { get; set; }
}
