using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a response from listing order custom attribute definitions.</summary>
public class ListOrderCustomAttributeDefinitionsResponse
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
