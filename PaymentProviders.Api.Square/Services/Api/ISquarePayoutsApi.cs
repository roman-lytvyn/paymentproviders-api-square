using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquarePayoutsApi
{
    [Get("/v2/payouts")]
    Task<ApiResponse<ListPayoutsResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/payouts/{payoutId}")]
    Task<ApiResponse<GetPayoutResponse>> Get(string payoutId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/payouts/{payoutId}/payout-entries")]
    Task<ApiResponse<ListPayoutEntriesResponse>> ListEntries(string payoutId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
