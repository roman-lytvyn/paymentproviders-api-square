using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareCardsApi
{
    [Get("/v2/cards")]
    Task<ApiResponse<ListCardsResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/cards")]
    Task<ApiResponse<CreateCardResponse>> Create([Body] CreateCardRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/cards/{cardId}")]
    Task<ApiResponse<RetrieveCardResponse>> Retrieve(string cardId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/cards/{cardId}/disable")]
    Task<ApiResponse<DisableCardResponse>> Disable(string cardId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
