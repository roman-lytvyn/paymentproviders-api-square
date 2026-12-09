using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an <c>UpsertSnippet</c> request.</summary>
public class UpsertSnippetRequest
{
    /// <summary>The snippet for the site.</summary>
    [JsonProperty("snippet")]
    public Snippet? Snippet { get; set; }
}
