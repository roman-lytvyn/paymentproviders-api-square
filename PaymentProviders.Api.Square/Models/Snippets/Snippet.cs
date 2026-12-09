using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents the snippet that is added to a Square Online site. The snippet code is injected into the <c>head</c> element of all pages on the site, except for checkout pages.</summary>
public class Snippet
{
    /// <summary>The Square-assigned ID for the snippet.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The ID of the site that contains the snippet.</summary>
    [JsonProperty("site_id")]
    public string? SiteId { get; set; }

    /// <summary>The snippet code, which can contain valid HTML, JavaScript, or both.</summary>
    [JsonProperty("content")]
    public string? Content { get; set; }

    /// <summary>The timestamp of when the snippet was initially added to the site, in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The timestamp of when the snippet was last updated on the site, in RFC 3339 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
