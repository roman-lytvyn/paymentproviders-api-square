using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareEventsApi
{
    [Post("/v2/events")]
    Task<ApiResponse<SearchEventsResponse>> SearchEvents([Body] SearchEventsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/events/disable")]
    Task<ApiResponse<DisableEventsResponse>> DisableEvents([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/events/enable")]
    Task<ApiResponse<EnableEventsResponse>> EnableEvents([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/events/types")]
    Task<ApiResponse<ListEventTypesResponse>> ListEventTypes([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
