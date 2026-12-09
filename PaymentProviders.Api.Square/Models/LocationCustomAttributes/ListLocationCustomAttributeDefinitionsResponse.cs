using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a ListLocationCustomAttributeDefinitions response. Either <c>custom_attribute_definitions</c>, an empty object, or <c>errors</c> is present in the response. If additional results are available, the <c>cursor</c> field is also present along with <c>custom_attribute_definitions</c>.</summary>
public class ListLocationCustomAttributeDefinitionsResponse
{
    /// <summary>The retrieved custom attribute definitions. If no custom attribute definitions are found, Square returns an empty object (<c>{}</c>).</summary>
    [JsonProperty("custom_attribute_definitions")]
    public List<CustomAttributeDefinition>? CustomAttributeDefinitions { get; set; }

    /// <summary>The cursor to provide in your next call to this endpoint to retrieve the next page of results for your original request. This field is present only if the request succeeded and additional results are available. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
