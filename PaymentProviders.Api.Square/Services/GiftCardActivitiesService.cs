using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class GiftCardActivitiesService
{
    private readonly SquareTransport _transport;

    internal GiftCardActivitiesService(SquareTransport transport) => _transport = transport;

    /// <summary>ListGiftCardActivities. Lists gift card activities. By default, you get gift card activities for all gift cards in the seller's account. You can optionally specify query parameters to filter the list. For example, you can get a list of gift card activities for a gift card, for all gift cards in a specific region, or for activities within a time window.</summary>
    public Task<SquareResponse<ListGiftCardActivitiesResponse>> ListAsync(GiftCardActivitiesListOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GiftCardActivitiesApi.List(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateGiftCardActivity. Creates a gift card activity to manage the balance or state of a gift card. For example, create an <c>ACTIVATE</c> activity to activate a gift card with an initial balance before first use.</summary>
    public Task<SquareResponse<CreateGiftCardActivityResponse>> CreateAsync(CreateGiftCardActivityRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GiftCardActivitiesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));
}
