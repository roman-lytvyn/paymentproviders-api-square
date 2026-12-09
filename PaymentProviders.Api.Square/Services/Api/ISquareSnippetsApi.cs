using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareSnippetsApi
{
    [Get("/v2/sites/{siteId}/snippet")]
    Task<ApiResponse<RetrieveSnippetResponse>> Retrieve(string siteId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/sites/{siteId}/snippet")]
    Task<ApiResponse<UpsertSnippetResponse>> Upsert(string siteId, [Body] UpsertSnippetRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/sites/{siteId}/snippet")]
    Task<ApiResponse<DeleteSnippetResponse>> Delete(string siteId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
