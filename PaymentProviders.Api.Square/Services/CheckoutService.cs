using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class CheckoutService
{
    private readonly SquareTransport _transport;

    internal CheckoutService(SquareTransport transport) => _transport = transport;

    /// <summary>RetrieveLocationSettings. Retrieves the location-level settings for a Square-hosted checkout page.</summary>
    public Task<SquareResponse<RetrieveLocationSettingsResponse>> RetrieveLocationSettingsAsync(string locationId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CheckoutApi.RetrieveLocationSettings(locationId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateLocationSettings. Updates the location-level settings for a Square-hosted checkout page.</summary>
    public Task<SquareResponse<UpdateLocationSettingsResponse>> UpdateLocationSettingsAsync(string locationId, UpdateLocationSettingsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CheckoutApi.UpdateLocationSettings(locationId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveMerchantSettings. Retrieves the merchant-level settings for a Square-hosted checkout page.</summary>
    public Task<SquareResponse<RetrieveMerchantSettingsResponse>> RetrieveMerchantSettingsAsync(SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CheckoutApi.RetrieveMerchantSettings(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateMerchantSettings. Updates the merchant-level settings for a Square-hosted checkout page.</summary>
    public Task<SquareResponse<UpdateMerchantSettingsResponse>> UpdateMerchantSettingsAsync(UpdateMerchantSettingsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CheckoutApi.UpdateMerchantSettings(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>ListPaymentLinks. Lists all payment links.</summary>
    public Task<SquareResponse<ListPaymentLinksResponse>> ListPaymentLinksAsync(CheckoutListPaymentLinksOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CheckoutApi.ListPaymentLinks(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreatePaymentLink. Creates a Square-hosted checkout page. Applications can share the resulting payment link with their buyer to pay for goods and services.</summary>
    public Task<SquareResponse<CreatePaymentLinkResponse>> CreatePaymentLinkAsync(CreatePaymentLinkRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CheckoutApi.CreatePaymentLink(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrievePaymentLink. Retrieves a payment link.</summary>
    public Task<SquareResponse<RetrievePaymentLinkResponse>> RetrievePaymentLinkAsync(string id, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CheckoutApi.RetrievePaymentLink(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdatePaymentLink. Updates a payment link. You can update the <c>payment_link</c> fields such as <c>description</c>, <c>checkout_options</c>, and <c>pre_populated_data</c>. You cannot update other fields such as the <c>order_id</c>, <c>version</c>, <c>URL</c>, or <c>timestamp</c> field.</summary>
    public Task<SquareResponse<UpdatePaymentLinkResponse>> UpdatePaymentLinkAsync(string id, UpdatePaymentLinkRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CheckoutApi.UpdatePaymentLink(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeletePaymentLink. Deletes a payment link.</summary>
    public Task<SquareResponse<DeletePaymentLinkResponse>> DeletePaymentLinkAsync(string id, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CheckoutApi.DeletePaymentLink(id, _transport.Headers(requestOptions), cancellationToken));
}
