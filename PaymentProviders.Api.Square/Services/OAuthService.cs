using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class OAuthService
{
    private readonly SquareTransport _transport;

    internal OAuthService(SquareTransport transport) => _transport = transport;

    /// <summary>RevokeToken. Revokes an access token generated with the OAuth flow. If an account has more than one OAuth access token for your application, this endpoint revokes all of them, regardless of which token you specify. __Important:__ The <c>Authorization</c> header for this endpoint must have the following format: Replace <c>APPLICATION_SECRET</c> with the application secret on the OAuth page for your application in the Developer Dashboard.</summary>
    public Task<SquareResponse<RevokeTokenResponse>> RevokeTokenAsync(RevokeTokenRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OAuthApi.RevokeToken(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>ObtainToken. Returns an OAuth access token and refresh token using the <c>authorization_code</c> or <c>refresh_token</c> grant type. When <c>grant_type</c> is <c>authorization_code</c>: - With the code flow, provide <c>code</c>, <c>client_id</c>, and <c>client_secret</c>. - With the PKCE flow, provide <c>code</c>, <c>client_id</c>, and <c>code_verifier</c>. When <c>grant_type</c> is <c>refresh_token</c>: - With the code flow, provide <c>refresh_token</c>, <c>client_id</c>, and <c>client_secret</c>. The response returns the same refresh token provided in the request. - With the PKCE flow, provide <c>refresh_token</c> and <c>client_id</c>. The response returns a new refresh token. You can use the <c>scopes</c> parameter to limit the set of permissions authorized by the access token. You can use the <c>short_lived</c> parameter to create an access token that expires in 24 hours. __Important:__ OAuth tokens should be encrypted and stored on a secure server. Application clients should never interact directly with OAuth tokens.</summary>
    public Task<SquareResponse<ObtainTokenResponse>> ObtainTokenAsync(ObtainTokenRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OAuthApi.ObtainToken(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveTokenStatus. Returns information about an OAuth access token or an application’s personal access token. Add the access token to the Authorization header of the request. __Important:__ The <c>Authorization</c> header you provide to this endpoint must have the following format: where <c>ACCESS_TOKEN</c> is a valid production authorization credential. If the access token is expired or not a valid access token, the endpoint returns an <c>UNAUTHORIZED</c> error.</summary>
    public Task<SquareResponse<RetrieveTokenStatusResponse>> RetrieveTokenStatusAsync(SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OAuthApi.RetrieveTokenStatus(_transport.Headers(requestOptions), cancellationToken));
}
