using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareLocationsApi
{
    [Get("/v2/locations")]
    Task<ApiResponse<ListLocationsResponse>> List([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/locations")]
    Task<ApiResponse<CreateLocationResponse>> Create([Body] CreateLocationRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/locations/{locationId}")]
    Task<ApiResponse<RetrieveLocationResponse>> Retrieve(string locationId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/locations/{locationId}")]
    Task<ApiResponse<UpdateLocationResponse>> Update(string locationId, [Body] UpdateLocationRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
