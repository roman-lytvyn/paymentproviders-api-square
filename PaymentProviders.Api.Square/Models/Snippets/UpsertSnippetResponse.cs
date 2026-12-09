using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an <c>UpsertSnippet</c> response. The response can include either <c>snippet</c> or <c>errors</c>.</summary>
public class UpsertSnippetResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The new or updated snippet.</summary>
    [JsonProperty("snippet")]
    public Snippet? Snippet { get; set; }
}
