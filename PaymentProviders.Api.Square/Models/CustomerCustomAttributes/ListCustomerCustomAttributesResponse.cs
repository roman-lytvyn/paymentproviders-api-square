using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a ListCustomerCustomAttributes response. Either <c>custom_attributes</c>, an empty object, or <c>errors</c> is present in the response. If additional results are available, the <c>cursor</c> field is also present along with <c>custom_attributes</c>.</summary>
public class ListCustomerCustomAttributesResponse
{
    /// <summary>The retrieved custom attributes. If <c>with_definitions</c> was set to <c>true</c> in the request, the custom attribute definition is returned in the <c>definition</c> field of each custom attribute. If no custom attributes are found, Square returns an empty object (<c>{}</c>).</summary>
    [JsonProperty("custom_attributes")]
    public List<CustomAttribute>? CustomAttributes { get; set; }

    /// <summary>The cursor to use in your next call to this endpoint to retrieve the next page of results for your original request. This field is present only if the request succeeded and additional results are available. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
