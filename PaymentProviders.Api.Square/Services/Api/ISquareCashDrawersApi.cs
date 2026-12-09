using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareCashDrawersApi
{
    [Get("/v2/cash-drawers/shifts")]
    Task<ApiResponse<ListCashDrawerShiftsResponse>> ListShifts([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/cash-drawers/shifts/{shiftId}")]
    Task<ApiResponse<RetrieveCashDrawerShiftResponse>> RetrieveShift(string shiftId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/cash-drawers/shifts/{shiftId}/events")]
    Task<ApiResponse<ListCashDrawerShiftEventsResponse>> ListShiftEvents(string shiftId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
