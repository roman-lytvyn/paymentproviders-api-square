using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareOAuthApi
{
    [Post("/oauth2/revoke")]
    Task<ApiResponse<RevokeTokenResponse>> RevokeToken([Body] RevokeTokenRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/oauth2/token")]
    Task<ApiResponse<ObtainTokenResponse>> ObtainToken([Body] ObtainTokenRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/oauth2/token/status")]
    Task<ApiResponse<RetrieveTokenStatusResponse>> RetrieveTokenStatus([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
