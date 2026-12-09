using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the response body of a request to the RegisterDomain endpoint. Either <c>errors</c> or <c>status</c> are present in a given response (never both).</summary>
public class RegisterDomainResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The status of the domain registration. See RegisterDomainResponseStatus for possible values. See RegisterDomainResponseStatus for possible values</summary>
    /// <seealso cref="RegisterDomainResponseStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
