using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareGiftCardActivitiesApi
{
    [Get("/v2/gift-cards/activities")]
    Task<ApiResponse<ListGiftCardActivitiesResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/gift-cards/activities")]
    Task<ApiResponse<CreateGiftCardActivityResponse>> Create([Body] CreateGiftCardActivityRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
