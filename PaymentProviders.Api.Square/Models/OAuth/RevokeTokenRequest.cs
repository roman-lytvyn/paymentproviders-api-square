using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class RevokeTokenRequest
{
    /// <summary>The Square-issued ID for your application, which is available on the OAuth page in the Developer Dashboard.</summary>
    [JsonProperty("client_id")]
    public string? ClientId { get; set; }

    /// <summary>The access token of the merchant whose token you want to revoke. Do not provide a value for <c>merchant_id</c> if you provide this parameter.</summary>
    [JsonProperty("access_token")]
    public string? AccessToken { get; set; }

    /// <summary>The ID of the merchant whose token you want to revoke. Do not provide a value for <c>access_token</c> if you provide this parameter.</summary>
    [JsonProperty("merchant_id")]
    public string? MerchantId { get; set; }

    /// <summary>If <c>true</c>, terminate the given single access token, but do not terminate the entire authorization. Default: <c>false</c></summary>
    [JsonProperty("revoke_only_access_token")]
    public bool? RevokeOnlyAccessToken { get; set; }
}
