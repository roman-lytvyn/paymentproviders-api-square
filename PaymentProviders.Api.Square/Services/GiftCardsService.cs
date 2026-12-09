using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class GiftCardsService
{
    private readonly SquareTransport _transport;

    internal GiftCardsService(SquareTransport transport) => _transport = transport;

    /// <summary>ListGiftCards. Lists all gift cards. You can specify optional filters to retrieve a subset of the gift cards. Results are sorted by <c>created_at</c> in ascending order.</summary>
    public Task<SquareResponse<ListGiftCardsResponse>> ListAsync(GiftCardsListOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GiftCardsApi.List(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateGiftCard. Creates a digital gift card or registers a physical (plastic) gift card. The resulting gift card has a <c>PENDING</c> state. To activate a gift card so that it can be redeemed for purchases, call CreateGiftCardActivity and create an <c>ACTIVATE</c> activity with the initial balance. Alternatively, you can use RefundPayment to refund a payment to the new gift card.</summary>
    public Task<SquareResponse<CreateGiftCardResponse>> CreateAsync(CreateGiftCardRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GiftCardsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveGiftCardFromGAN. Retrieves a gift card using the gift card account number (GAN).</summary>
    public Task<SquareResponse<RetrieveGiftCardFromGANResponse>> RetrieveFromGanAsync(RetrieveGiftCardFromGANRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GiftCardsApi.RetrieveFromGan(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveGiftCardFromNonce. Retrieves a gift card using a secure payment token that represents the gift card.</summary>
    public Task<SquareResponse<RetrieveGiftCardFromNonceResponse>> RetrieveFromNonceAsync(RetrieveGiftCardFromNonceRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GiftCardsApi.RetrieveFromNonce(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>LinkCustomerToGiftCard. Links a customer to a gift card, which is also referred to as adding a card on file.</summary>
    public Task<SquareResponse<LinkCustomerToGiftCardResponse>> LinkCustomerAsync(string giftCardId, LinkCustomerToGiftCardRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GiftCardsApi.LinkCustomer(giftCardId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UnlinkCustomerFromGiftCard. Unlinks a customer from a gift card, which is also referred to as removing a card on file.</summary>
    public Task<SquareResponse<UnlinkCustomerFromGiftCardResponse>> UnlinkCustomerAsync(string giftCardId, UnlinkCustomerFromGiftCardRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GiftCardsApi.UnlinkCustomer(giftCardId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveGiftCard. Retrieves a gift card using the gift card ID.</summary>
    public Task<SquareResponse<RetrieveGiftCardResponse>> RetrieveAsync(string id, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GiftCardsApi.Retrieve(id, _transport.Headers(requestOptions), cancellationToken));
}
