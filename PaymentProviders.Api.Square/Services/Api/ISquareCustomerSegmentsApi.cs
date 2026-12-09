using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareCustomerSegmentsApi
{
    [Get("/v2/customers/segments")]
    Task<ApiResponse<ListCustomerSegmentsResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/customers/segments/{segmentId}")]
    Task<ApiResponse<RetrieveCustomerSegmentResponse>> Retrieve(string segmentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
