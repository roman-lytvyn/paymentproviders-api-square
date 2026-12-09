using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class ChannelsService
{
    private readonly SquareTransport _transport;

    internal ChannelsService(SquareTransport transport) => _transport = transport;

    /// <summary>ListChannels.</summary>
    public Task<SquareResponse<ListChannelsResponse>> ListAsync(ChannelsListOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChannelsApi.List(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BulkRetrieveChannels.</summary>
    public Task<SquareResponse<BulkRetrieveChannelsResponse>> BulkRetrieveAsync(BulkRetrieveChannelsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChannelsApi.BulkRetrieve(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveChannel.</summary>
    public Task<SquareResponse<RetrieveChannelResponse>> RetrieveAsync(string channelId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChannelsApi.Retrieve(channelId, _transport.Headers(requestOptions), cancellationToken));
}
