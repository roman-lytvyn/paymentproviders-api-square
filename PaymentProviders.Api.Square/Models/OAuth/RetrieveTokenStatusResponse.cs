using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the response body of a request to the <c>RetrieveTokenStatus</c> endpoint.</summary>
public class RetrieveTokenStatusResponse
{
    /// <summary>The list of scopes associated with an access token.</summary>
    [JsonProperty("scopes")]
    public List<string>? Scopes { get; set; }

    /// <summary>The date and time when the <c>access_token</c> expires, in RFC 3339 format. Empty if the token never expires.</summary>
    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    /// <summary>The Square-issued application ID associated with the access token. This is the same application ID used to obtain the token.</summary>
    [JsonProperty("client_id")]
    public string? ClientId { get; set; }

    /// <summary>The ID of the authorizing merchant's business.</summary>
    [JsonProperty("merchant_id")]
    public string? MerchantId { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
