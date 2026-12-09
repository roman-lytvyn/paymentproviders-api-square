using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareOrdersApi
{
    [Post("/v2/orders")]
    Task<ApiResponse<CreateOrderResponse>> Create([Body] CreateOrderRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/orders/batch-retrieve")]
    Task<ApiResponse<BatchRetrieveOrdersResponse>> BatchRetrieve([Body] BatchRetrieveOrdersRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/orders/calculate")]
    Task<ApiResponse<CalculateOrderResponse>> Calculate([Body] CalculateOrderRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/orders/clone")]
    Task<ApiResponse<CloneOrderResponse>> Clone([Body] CloneOrderRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/orders/search")]
    Task<ApiResponse<SearchOrdersResponse>> Search([Body] SearchOrdersRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/orders/{orderId}")]
    Task<ApiResponse<RetrieveOrderResponse>> Retrieve(string orderId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/orders/{orderId}")]
    Task<ApiResponse<UpdateOrderResponse>> Update(string orderId, [Body] UpdateOrderRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/orders/{orderId}/pay")]
    Task<ApiResponse<PayOrderResponse>> Pay(string orderId, [Body] PayOrderRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
