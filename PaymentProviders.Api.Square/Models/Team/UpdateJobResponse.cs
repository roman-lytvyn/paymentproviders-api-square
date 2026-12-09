using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an UpdateJob response. Either <c>job</c> or <c>errors</c> is present in the response.</summary>
public class UpdateJobResponse
{
    /// <summary>The updated job.</summary>
    [JsonProperty("job")]
    public Job? Job { get; set; }

    /// <summary>The errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
