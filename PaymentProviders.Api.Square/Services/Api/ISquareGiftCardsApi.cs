using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareGiftCardsApi
{
    [Get("/v2/gift-cards")]
    Task<ApiResponse<ListGiftCardsResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/gift-cards")]
    Task<ApiResponse<CreateGiftCardResponse>> Create([Body] CreateGiftCardRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/gift-cards/from-gan")]
    Task<ApiResponse<RetrieveGiftCardFromGANResponse>> RetrieveFromGan([Body] RetrieveGiftCardFromGANRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/gift-cards/from-nonce")]
    Task<ApiResponse<RetrieveGiftCardFromNonceResponse>> RetrieveFromNonce([Body] RetrieveGiftCardFromNonceRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/gift-cards/{giftCardId}/link-customer")]
    Task<ApiResponse<LinkCustomerToGiftCardResponse>> LinkCustomer(string giftCardId, [Body] LinkCustomerToGiftCardRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/gift-cards/{giftCardId}/unlink-customer")]
    Task<ApiResponse<UnlinkCustomerFromGiftCardResponse>> UnlinkCustomer(string giftCardId, [Body] UnlinkCustomerFromGiftCardRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/gift-cards/{id}")]
    Task<ApiResponse<RetrieveGiftCardResponse>> Retrieve(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
