using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class BatchRetrieveCatalogObjectsResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>A list of CatalogObjects returned.</summary>
    [JsonProperty("objects")]
    public List<CatalogObject>? Objects { get; set; }

    /// <summary>A list of CatalogObjects referenced by the object in the <c>objects</c> field.</summary>
    [JsonProperty("related_objects")]
    public List<CatalogObject>? RelatedObjects { get; set; }

    /// <summary>A list of CatalogObjects referenced by the object in the <c>objects</c> field and specifically requested.</summary>
    [JsonProperty("included_resources")]
    public IncludedResources? IncludedResources { get; set; }
}
