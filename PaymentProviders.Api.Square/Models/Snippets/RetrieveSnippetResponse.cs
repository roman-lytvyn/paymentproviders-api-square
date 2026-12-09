using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a <c>RetrieveSnippet</c> response. The response can include either <c>snippet</c> or <c>errors</c>.</summary>
public class RetrieveSnippetResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The retrieved snippet.</summary>
    [JsonProperty("snippet")]
    public Snippet? Snippet { get; set; }
}
