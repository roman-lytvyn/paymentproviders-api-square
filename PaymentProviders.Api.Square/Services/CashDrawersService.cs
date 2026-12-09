using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class CashDrawersService
{
    private readonly SquareTransport _transport;

    internal CashDrawersService(SquareTransport transport) => _transport = transport;

    /// <summary>ListCashDrawerShifts. Provides the details for all of the cash drawer shifts for a location in a date range.</summary>
    public Task<SquareResponse<ListCashDrawerShiftsResponse>> ListShiftsAsync(string locationId, CashDrawersListShiftsOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CashDrawersApi.ListShifts(SquareQuery.From(options?.ToQuery()).Add("location_id", locationId).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveCashDrawerShift. Provides the summary details for a single cash drawer shift. See ListCashDrawerShiftEvents for a list of cash drawer shift events.</summary>
    public Task<SquareResponse<RetrieveCashDrawerShiftResponse>> RetrieveShiftAsync(string shiftId, string locationId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CashDrawersApi.RetrieveShift(shiftId, SquareQuery.From(null).Add("location_id", locationId).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>ListCashDrawerShiftEvents. Provides a paginated list of events for a single cash drawer shift.</summary>
    public Task<SquareResponse<ListCashDrawerShiftEventsResponse>> ListShiftEventsAsync(string shiftId, string locationId, CashDrawersListShiftEventsOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CashDrawersApi.ListShiftEvents(shiftId, SquareQuery.From(options?.ToQuery()).Add("location_id", locationId).Values, _transport.Headers(requestOptions), cancellationToken));
}
