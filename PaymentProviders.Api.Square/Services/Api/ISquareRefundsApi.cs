using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareRefundsApi
{
    [Get("/v2/refunds")]
    Task<ApiResponse<ListPaymentRefundsResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/refunds")]
    Task<ApiResponse<RefundPaymentResponse>> RefundPayment([Body] RefundPaymentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/refunds/{refundId}")]
    Task<ApiResponse<GetPaymentRefundResponse>> Get(string refundId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
