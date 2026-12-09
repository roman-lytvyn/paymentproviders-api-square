using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class SearchCatalogObjectsResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The pagination cursor to be used in a subsequent request. If unset, this is the final response. See Pagination for more information.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>The CatalogObjects returned.</summary>
    [JsonProperty("objects")]
    public List<CatalogObject>? Objects { get; set; }

    /// <summary>A list of CatalogObjects referenced by the objects in the <c>objects</c> field.</summary>
    [JsonProperty("related_objects")]
    public List<CatalogObject>? RelatedObjects { get; set; }

    /// <summary>When the associated product catalog was last updated. Will match the value for <c>end_time</c> or <c>cursor</c> if either field is included in the <c>SearchCatalog</c> request.</summary>
    [JsonProperty("latest_time")]
    public string? LatestTime { get; set; }

    /// <summary>A list of CatalogObjects referenced by the object in the <c>objects</c> field and specifically requested.</summary>
    [JsonProperty("included_resources")]
    public IncludedResources? IncludedResources { get; set; }
}
