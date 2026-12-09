using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class EventsService
{
    private readonly SquareTransport _transport;

    internal EventsService(SquareTransport transport) => _transport = transport;

    /// <summary>SearchEvents. Search for Square API events that occur within a 28-day timeframe.</summary>
    public Task<SquareResponse<SearchEventsResponse>> SearchEventsAsync(SearchEventsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.EventsApi.SearchEvents(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DisableEvents. Disables events to prevent them from being searchable. All events are disabled by default. You must enable events to make them searchable. Disabling events for a specific time period prevents them from being searchable, even if you re-enable them later.</summary>
    public Task<SquareResponse<DisableEventsResponse>> DisableEventsAsync(SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.EventsApi.DisableEvents(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>EnableEvents. Enables events to make them searchable. Only events that occur while in the enabled state are searchable.</summary>
    public Task<SquareResponse<EnableEventsResponse>> EnableEventsAsync(SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.EventsApi.EnableEvents(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>ListEventTypes. Lists all event types that you can subscribe to as webhooks or query using the Events API.</summary>
    public Task<SquareResponse<ListEventTypesResponse>> ListEventTypesAsync(EventsListEventTypesOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.EventsApi.ListEventTypes(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
