using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareTransferOrderApi
{
    [Post("/v2/transfer-orders")]
    Task<ApiResponse<CreateTransferOrderResponse>> Create([Body] CreateTransferOrderRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/transfer-orders/search")]
    Task<ApiResponse<SearchTransferOrdersResponse>> Search([Body] SearchTransferOrdersRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/transfer-orders/{transferOrderId}")]
    Task<ApiResponse<RetrieveTransferOrderResponse>> Retrieve(string transferOrderId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/transfer-orders/{transferOrderId}")]
    Task<ApiResponse<UpdateTransferOrderResponse>> Update(string transferOrderId, [Body] UpdateTransferOrderRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/transfer-orders/{transferOrderId}")]
    Task<ApiResponse<DeleteTransferOrderResponse>> Delete(string transferOrderId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/transfer-orders/{transferOrderId}/cancel")]
    Task<ApiResponse<CancelTransferOrderResponse>> Cancel(string transferOrderId, [Body] CancelTransferOrderRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/transfer-orders/{transferOrderId}/receive")]
    Task<ApiResponse<ReceiveTransferOrderResponse>> Receive(string transferOrderId, [Body] ReceiveTransferOrderRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/transfer-orders/{transferOrderId}/start")]
    Task<ApiResponse<StartTransferOrderResponse>> Start(string transferOrderId, [Body] StartTransferOrderRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
