using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class MerchantsService
{
    private readonly SquareTransport _transport;

    internal MerchantsService(SquareTransport transport) => _transport = transport;

    /// <summary>ListMerchants. Provides details about the merchant associated with a given access token. The access token used to connect your application to a Square seller is associated with a single merchant. That means that <c>ListMerchants</c> returns a list with a single <c>Merchant</c> object. You can specify your personal access token to get your own merchant information or specify an OAuth token to get the information for the merchant that granted your application access. If you know the merchant ID, you can also use the RetrieveMerchant endpoint to retrieve the merchant information.</summary>
    public Task<SquareResponse<ListMerchantsResponse>> ListAsync(MerchantsListOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantsApi.List(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveMerchant. Retrieves the <c>Merchant</c> object for the given <c>merchant_id</c>.</summary>
    public Task<SquareResponse<RetrieveMerchantResponse>> RetrieveAsync(string merchantId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantsApi.Retrieve(merchantId, _transport.Headers(requestOptions), cancellationToken));
}
