using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the response body of a request to the RetrieveCustomerGroup endpoint. Either <c>errors</c> or <c>group</c> is present in a given response (never both).</summary>
public class RetrieveCustomerGroupResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The retrieved customer group.</summary>
    [JsonProperty("group")]
    public CustomerGroup? Group { get; set; }
}
