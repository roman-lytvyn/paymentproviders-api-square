using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the response body returned from the SearchCatalogItems endpoint.</summary>
public class SearchCatalogItemsResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>Returned items matching the specified query expressions.</summary>
    [JsonProperty("items")]
    public List<CatalogObject>? Items { get; set; }

    /// <summary>Pagination token used in the next request to return more of the search result.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Ids of returned item variations matching the specified query expression.</summary>
    [JsonProperty("matched_variation_ids")]
    public List<string>? MatchedVariationIds { get; set; }

    /// <summary>Related resources included in the response as requested via include_options</summary>
    [JsonProperty("included_resources")]
    public IncludedResources? IncludedResources { get; set; }
}
