using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The creation source filter. If one or more creation sources are set, customer profiles are included in, or excluded from, the result if they match at least one of the filter criteria.</summary>
public class CustomerCreationSourceFilter
{
    /// <summary>The list of creation sources used as filtering criteria. See CustomerCreationSource for possible values</summary>
    /// <seealso cref="CustomerCreationSource"/>
    [JsonProperty("values")]
    public List<string>? Values { get; set; }

    /// <summary>Indicates whether a customer profile matching the filter criteria should be included in the result or excluded from the result. Default: <c>INCLUDE</c>. See CustomerInclusionExclusion for possible values</summary>
    /// <seealso cref="CustomerInclusionExclusion"/>
    [JsonProperty("rule")]
    public string? Rule { get; set; }
}
