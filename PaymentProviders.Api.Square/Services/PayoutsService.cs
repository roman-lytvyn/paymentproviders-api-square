using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class PayoutsService
{
    private readonly SquareTransport _transport;

    internal PayoutsService(SquareTransport transport) => _transport = transport;

    /// <summary>ListPayouts. Retrieves a list of all payouts for the default location. You can filter payouts by location ID, status, time range, and order them in ascending or descending order. To call this endpoint, set <c>PAYOUTS_READ</c> for the OAuth scope.</summary>
    public Task<SquareResponse<ListPayoutsResponse>> ListAsync(PayoutsListOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutsApi.List(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>GetPayout. Retrieves details of a specific payout identified by a payout ID. To call this endpoint, set <c>PAYOUTS_READ</c> for the OAuth scope.</summary>
    public Task<SquareResponse<GetPayoutResponse>> GetAsync(string payoutId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutsApi.Get(payoutId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>ListPayoutEntries. Retrieves a list of all payout entries for a specific payout. To call this endpoint, set <c>PAYOUTS_READ</c> for the OAuth scope.</summary>
    public Task<SquareResponse<ListPayoutEntriesResponse>> ListEntriesAsync(string payoutId, PayoutsListEntriesOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutsApi.ListEntries(payoutId, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
