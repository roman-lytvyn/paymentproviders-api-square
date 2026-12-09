using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareSitesApi
{
    [Get("/v2/sites")]
    Task<ApiResponse<ListSitesResponse>> List([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
