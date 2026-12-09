using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareMerchantsApi
{
    [Get("/v2/merchants")]
    Task<ApiResponse<ListMerchantsResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/merchants/{merchantId}")]
    Task<ApiResponse<RetrieveMerchantResponse>> Retrieve(string merchantId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
