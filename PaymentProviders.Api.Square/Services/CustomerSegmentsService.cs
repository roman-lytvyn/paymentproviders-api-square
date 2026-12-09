using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class CustomerSegmentsService
{
    private readonly SquareTransport _transport;

    internal CustomerSegmentsService(SquareTransport transport) => _transport = transport;

    /// <summary>ListCustomerSegments. Retrieves the list of customer segments of a business.</summary>
    public Task<SquareResponse<ListCustomerSegmentsResponse>> ListAsync(CustomerSegmentsListOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerSegmentsApi.List(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveCustomerSegment. Retrieves a specific customer segment as identified by the <c>segment_id</c> value.</summary>
    public Task<SquareResponse<RetrieveCustomerSegmentResponse>> RetrieveAsync(string segmentId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerSegmentsApi.Retrieve(segmentId, _transport.Headers(requestOptions), cancellationToken));
}
