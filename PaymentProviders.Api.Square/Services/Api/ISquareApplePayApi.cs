using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareApplePayApi
{
    [Post("/v2/apple-pay/domains")]
    Task<ApiResponse<RegisterDomainResponse>> RegisterDomain([Body] RegisterDomainRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
