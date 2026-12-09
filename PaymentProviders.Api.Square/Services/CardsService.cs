using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class CardsService
{
    private readonly SquareTransport _transport;

    internal CardsService(SquareTransport transport) => _transport = transport;

    /// <summary>ListCards. Retrieves a list of cards owned by the account making the request. A max of 25 cards will be returned.</summary>
    public Task<SquareResponse<ListCardsResponse>> ListAsync(CardsListOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardsApi.List(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateCard. Adds a card on file to an existing merchant.</summary>
    public Task<SquareResponse<CreateCardResponse>> CreateAsync(CreateCardRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveCard. Retrieves details for a specific Card.</summary>
    public Task<SquareResponse<RetrieveCardResponse>> RetrieveAsync(string cardId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardsApi.Retrieve(cardId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DisableCard. Disables the card, preventing any further updates or charges. Disabling an already disabled card is allowed but has no effect.</summary>
    public Task<SquareResponse<DisableCardResponse>> DisableAsync(string cardId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardsApi.Disable(cardId, _transport.Headers(requestOptions), cancellationToken));
}
