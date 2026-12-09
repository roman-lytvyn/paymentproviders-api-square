using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class RevokeTokenResponse
{
    /// <summary>If the request is successful, this is <c>true</c>.</summary>
    [JsonProperty("success")]
    public bool? Success { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
