using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a Square Online site, which is an online store for a Square seller.</summary>
public class Site
{
    /// <summary>The Square-assigned ID of the site.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The title of the site.</summary>
    [JsonProperty("site_title")]
    public string? SiteTitle { get; set; }

    /// <summary>The domain of the site (without the protocol). For example, <c>mysite1.square.site</c>.</summary>
    [JsonProperty("domain")]
    public string? Domain { get; set; }

    /// <summary>Indicates whether the site is published.</summary>
    [JsonProperty("is_published")]
    public bool? IsPublished { get; set; }

    /// <summary>The timestamp of when the site was created, in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The timestamp of when the site was last updated, in RFC 3339 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
