using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an ObtainToken request.</summary>
public class ObtainTokenRequest
{
    /// <summary>The Square-issued ID of your application, which is available as the Application ID on the OAuth page in the Developer Console. Required for the code flow and PKCE flow for any grant type.</summary>
    [JsonProperty("client_id")]
    public string? ClientId { get; set; }

    /// <summary>The secret key for your application, which is available as the Application secret on the OAuth page in the Developer Console. Required for the code flow for any grant type. Don't confuse your client secret with your personal access token.</summary>
    [JsonProperty("client_secret")]
    public string? ClientSecret { get; set; }

    /// <summary>The authorization code to exchange for an OAuth access token. This is the <c>code</c> value that Square sent to your redirect URL in the authorization response. Required for the code flow and PKCE flow if <c>grant_type</c> is <c>authorization_code</c>.</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>The redirect URL for your application, which you registered as the Redirect URL on the OAuth page in the Developer Console. Required for the code flow and PKCE flow if <c>grant_type</c> is <c>authorization_code</c> and you provided the <c>redirect_uri</c> parameter in your authorization URL.</summary>
    [JsonProperty("redirect_uri")]
    public string? RedirectUri { get; set; }

    /// <summary>The method used to obtain an OAuth access token. The request must include the credential that corresponds to the specified grant type. Valid values are: - <c>authorization_code</c> - Requires the <c>code</c> field. - <c>refresh_token</c> - Requires the <c>refresh_token</c> field. - <c>migration_token</c> - LEGACY for access tokens obtained using a Square API version prior to 2019-03-13. Requires the <c>migration_token</c> field.</summary>
    /// <seealso cref="ObtainTokenRequestGrantType"/>
    [JsonProperty("grant_type")]
    public string? GrantType { get; set; }

    /// <summary>A valid refresh token used to generate a new OAuth access token. This is a refresh token that was returned in a previous <c>ObtainToken</c> response. Required for the code flow and PKCE flow if <c>grant_type</c> is <c>refresh_token</c>.</summary>
    [JsonProperty("refresh_token")]
    public string? RefreshToken { get; set; }

    /// <summary>__LEGACY__ A valid access token (obtained using a Square API version prior to 2019-03-13) used to generate a new OAuth access token. Required if <c>grant_type</c> is <c>migration_token</c>. For more information, see Migrate to Using Refresh Tokens.</summary>
    [JsonProperty("migration_token")]
    public string? MigrationToken { get; set; }

    /// <summary>The list of permissions that are explicitly requested for the access token. For example, ["MERCHANT_PROFILE_READ","PAYMENTS_READ","BANK_ACCOUNTS_READ"]. The returned access token is limited to the permissions that are the intersection of these requested permissions and those authorized by the provided <c>refresh_token</c>. Optional for the code flow and PKCE flow if <c>grant_type</c> is <c>refresh_token</c>.</summary>
    [JsonProperty("scopes")]
    public List<string>? Scopes { get; set; }

    /// <summary>Indicates whether the returned access token should expire in 24 hours. Optional for the code flow and PKCE flow for any grant type. The default value is <c>false</c>.</summary>
    [JsonProperty("short_lived")]
    public bool? ShortLived { get; set; }

    /// <summary>The secret your application generated for the authorization request used to obtain the authorization code. This is the source of the <c>code_challenge</c> hash you provided in your authorization URL. Required for the PKCE flow if <c>grant_type</c> is <c>authorization_code</c>.</summary>
    [JsonProperty("code_verifier")]
    public string? CodeVerifier { get; set; }

    /// <summary>Indicates whether to use a JWT (JSON Web Token) as the OAuth access token. When set to <c>true</c>, the OAuth flow returns a JWT to your application, used in the same way as a regular token. The default value is <c>false</c>.</summary>
    [JsonProperty("use_jwt")]
    public bool? UseJwt { get; set; }
}
