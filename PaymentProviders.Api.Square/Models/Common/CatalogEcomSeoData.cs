using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>SEO data for for a seller's Square Online store.</summary>
public class CatalogEcomSeoData
{
    /// <summary>The SEO title used for the Square Online store.</summary>
    [JsonProperty("page_title")]
    public string? PageTitle { get; set; }

    /// <summary>The SEO description used for the Square Online store.</summary>
    [JsonProperty("page_description")]
    public string? PageDescription { get; set; }

    /// <summary>The SEO permalink used for the Square Online store.</summary>
    [JsonProperty("permalink")]
    public string? Permalink { get; set; }
}
