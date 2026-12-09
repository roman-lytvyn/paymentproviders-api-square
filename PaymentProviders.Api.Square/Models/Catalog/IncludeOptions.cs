using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Options to include related resources of the requested <c>CatalogObject</c>s. Related resources will be included in <c>IncludedResources</c> in the response.</summary>
public class IncludeOptions
{
    /// <summary>Resources to include in the response. See IncludeType for possible values</summary>
    /// <seealso cref="IncludeType"/>
    [JsonProperty("include")]
    public List<string>? Include { get; set; }
}
