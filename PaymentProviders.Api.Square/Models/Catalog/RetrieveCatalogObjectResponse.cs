using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class RetrieveCatalogObjectResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The <c>CatalogObject</c>s returned.</summary>
    [JsonProperty("object")]
    public CatalogObject? Object { get; set; }

    /// <summary>A list of <c>CatalogObject</c>s referenced by the object in the <c>object</c> field.</summary>
    [JsonProperty("related_objects")]
    public List<CatalogObject>? RelatedObjects { get; set; }
}
