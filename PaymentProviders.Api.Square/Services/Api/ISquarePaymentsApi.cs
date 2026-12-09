using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquarePaymentsApi
{
    [Get("/v2/payments")]
    Task<ApiResponse<ListPaymentsResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/payments")]
    Task<ApiResponse<CreatePaymentResponse>> Create([Body] CreatePaymentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/payments/cancel")]
    Task<ApiResponse<CancelPaymentByIdempotencyKeyResponse>> CancelByIdempotencyKey([Body] CancelPaymentByIdempotencyKeyRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/payments/{paymentId}")]
    Task<ApiResponse<GetPaymentResponse>> Get(string paymentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/payments/{paymentId}")]
    Task<ApiResponse<UpdatePaymentResponse>> Update(string paymentId, [Body] UpdatePaymentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/payments/{paymentId}/cancel")]
    Task<ApiResponse<CancelPaymentResponse>> Cancel(string paymentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/payments/{paymentId}/complete")]
    Task<ApiResponse<CompletePaymentResponse>> Complete(string paymentId, [Body] CompletePaymentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
