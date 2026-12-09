using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class SitesService
{
    private readonly SquareTransport _transport;

    internal SitesService(SquareTransport transport) => _transport = transport;

    /// <summary>ListSites. Lists the Square Online sites that belong to a seller. Sites are listed in descending order by the <c>created_at</c> date. __Note:__ Square Online APIs are publicly available as part of an early access program. For more information, see Early access program for Square Online APIs.</summary>
    public Task<SquareResponse<ListSitesResponse>> ListAsync(SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SitesApi.List(_transport.Headers(requestOptions), cancellationToken));
}
