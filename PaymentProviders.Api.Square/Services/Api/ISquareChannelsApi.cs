using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareChannelsApi
{
    [Get("/v2/channels")]
    Task<ApiResponse<ListChannelsResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/channels/bulk-retrieve")]
    Task<ApiResponse<BulkRetrieveChannelsResponse>> BulkRetrieve([Body] BulkRetrieveChannelsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/channels/{channelId}")]
    Task<ApiResponse<RetrieveChannelResponse>> Retrieve(string channelId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
