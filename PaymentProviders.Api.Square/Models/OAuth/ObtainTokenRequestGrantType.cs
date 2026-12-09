namespace PaymentProviders.Api.Square.Models;

/// <summary>The method used to obtain an OAuth access token. The request must include the credential that corresponds to the specified grant type. Valid values are: - <c>authorization_code</c> - Requires the <c>code</c> field. - <c>refresh_token</c> - Requires the <c>refresh_token</c> field. - <c>migration_token</c> - LEGACY for access tokens obtained using a Square API version prior to 2019-03-13. Requires the <c>migration_token</c> field.</summary>
public static class ObtainTokenRequestGrantType
{
    public const string AuthorizationCode = "authorization_code";

    public const string RefreshToken = "refresh_token";

    public const string MigrationToken = "migration_token";
}
