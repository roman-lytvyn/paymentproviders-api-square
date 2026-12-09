using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CreateCatalogImageResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The newly created <c>CatalogImage</c> including a Square-generated URL for the encapsulated image file.</summary>
    [JsonProperty("image")]
    public CatalogObject? Image { get; set; }
}
