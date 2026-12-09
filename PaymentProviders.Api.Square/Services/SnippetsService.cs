using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class SnippetsService
{
    private readonly SquareTransport _transport;

    internal SnippetsService(SquareTransport transport) => _transport = transport;

    /// <summary>RetrieveSnippet. Retrieves your snippet from a Square Online site. A site can contain snippets from multiple snippet applications, but you can retrieve only the snippet that was added by your application. You can call ListSites to get the IDs of the sites that belong to a seller. __Note:__ Square Online APIs are publicly available as part of an early access program. For more information, see Early access program for Square Online APIs.</summary>
    public Task<SquareResponse<RetrieveSnippetResponse>> RetrieveAsync(string siteId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SnippetsApi.Retrieve(siteId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpsertSnippet. Adds a snippet to a Square Online site or updates the existing snippet on the site. The snippet code is appended to the end of the <c>head</c> element on every page of the site, except checkout pages. A snippet application can add one snippet to a given site. You can call ListSites to get the IDs of the sites that belong to a seller. __Note:__ Square Online APIs are publicly available as part of an early access program. For more information, see Early access program for Square Online APIs.</summary>
    public Task<SquareResponse<UpsertSnippetResponse>> UpsertAsync(string siteId, UpsertSnippetRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SnippetsApi.Upsert(siteId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteSnippet. Removes your snippet from a Square Online site. You can call ListSites to get the IDs of the sites that belong to a seller. __Note:__ Square Online APIs are publicly available as part of an early access program. For more information, see Early access program for Square Online APIs.</summary>
    public Task<SquareResponse<DeleteSnippetResponse>> DeleteAsync(string siteId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SnippetsApi.Delete(siteId, _transport.Headers(requestOptions), cancellationToken));
}
