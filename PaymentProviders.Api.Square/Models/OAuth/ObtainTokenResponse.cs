using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an ObtainToken response.</summary>
public class ObtainTokenResponse
{
    /// <summary>An OAuth access token used to authorize Square API requests on behalf of the seller. Include this token as a bearer token in the <c>Authorization</c> header of your API requests. OAuth access tokens expire in 30 days (except <c>short_lived</c> access tokens). You should call <c>ObtainToken</c> and provide the returned <c>refresh_token</c> to get a new access token well before the current one expires. For more information, see OAuth API: Walkthrough.</summary>
    [JsonProperty("access_token")]
    public string? AccessToken { get; set; }

    /// <summary>The type of access token. This value is always <c>bearer</c>.</summary>
    [JsonProperty("token_type")]
    public string? TokenType { get; set; }

    /// <summary>The timestamp of when the <c>access_token</c> expires, in ISO 8601 format.</summary>
    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    /// <summary>The ID of the authorizing merchant (seller), which represents a business.</summary>
    [JsonProperty("merchant_id")]
    public string? MerchantId { get; set; }

    /// <summary>__LEGACY__ The ID of merchant's subscription. The ID is only present if the merchant signed up for a subscription plan during authorization.</summary>
    [JsonProperty("subscription_id")]
    public string? SubscriptionId { get; set; }

    /// <summary>__LEGACY__ The ID of the subscription plan the merchant signed up for. The ID is only present if the merchant signed up for a subscription plan during authorization.</summary>
    [JsonProperty("plan_id")]
    public string? PlanId { get; set; }

    /// <summary>The OpenID token that belongs to this person. This token is only present if the <c>OPENID</c> scope is included in the authorization request. Deprecated at version 2021-09-15. Square doesn't support OpenID or other single sign-on (SSO) protocols on top of OAuth.</summary>
    [JsonProperty("id_token")]
    public string? IdToken { get; set; }

    /// <summary>A refresh token that can be used in an <c>ObtainToken</c> request to generate a new access token. With the code flow: - For the <c>authorization_code</c> grant type, the refresh token is multi-use and never expires. - For the <c>refresh_token</c> grant type, the response returns the same refresh token. With the PKCE flow: - For the <c>authorization_code</c> grant type, the refresh token is single-use and expires in 90 days. - For the <c>refresh_token</c> grant type, the refresh token is a new single-use refresh token that expires in 90 days. For more information, see Refresh, Revoke, and Limit the Scope of OAuth Tokens.</summary>
    [JsonProperty("refresh_token")]
    public string? RefreshToken { get; set; }

    /// <summary>Indicates whether the access_token is short lived. If <c>true</c>, the access token expires in 24 hours. If <c>false</c>, the access token expires in 30 days.</summary>
    [JsonProperty("short_lived")]
    public bool? ShortLived { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The timestamp of when the <c>refresh_token</c> expires, in ISO 8601 format. This field is only returned for the PKCE flow.</summary>
    [JsonProperty("refresh_token_expires_at")]
    public string? RefreshTokenExpiresAt { get; set; }
}
