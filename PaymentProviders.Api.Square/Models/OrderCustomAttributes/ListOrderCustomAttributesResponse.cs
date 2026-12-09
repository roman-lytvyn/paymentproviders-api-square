using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a response from listing order custom attributes.</summary>
public class ListOrderCustomAttributesResponse
{
    /// <summary>The retrieved custom attributes. If no custom attribute are found, Square returns an empty object (<c>{}</c>).</summary>
    [JsonProperty("custom_attributes")]
    public List<CustomAttribute>? CustomAttributes { get; set; }

    /// <summary>The cursor to provide in your next call to this endpoint to retrieve the next page of results for your original request. This field is present only if the request succeeded and additional results are available. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
