using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The query filter to return the search result(s) by exact match of the specified <c>attribute_name</c> and any of the <c>attribute_values</c>.</summary>
public class CatalogQuerySet
{
    /// <summary>The name of the attribute to be searched. Matching of the attribute name is exact.</summary>
    [JsonProperty("attribute_name")]
    public string? AttributeName { get; set; }

    /// <summary>The desired values of the search attribute. Matching of the attribute values is exact and case insensitive. A maximum of 250 values may be searched in a request.</summary>
    [JsonProperty("attribute_values")]
    public List<string>? AttributeValues { get; set; }
}
