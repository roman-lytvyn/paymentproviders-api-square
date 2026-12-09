using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class LocationsService
{
    private readonly SquareTransport _transport;

    internal LocationsService(SquareTransport transport) => _transport = transport;

    /// <summary>ListLocations. Provides details about all of the seller's locations, including those with an inactive status. Locations are listed alphabetically by <c>name</c>.</summary>
    public Task<SquareResponse<ListLocationsResponse>> ListAsync(SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LocationsApi.List(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateLocation. Creates a location. Creating new locations allows for separate configuration of receipt layouts, item prices, and sales reports. Developers can use locations to separate sales activity through applications that integrate with Square from sales activity elsewhere in a seller's account. Locations created programmatically with the Locations API last forever and are visible to the seller for their own management. Therefore, ensure that each location has a sensible and unique name.</summary>
    public Task<SquareResponse<CreateLocationResponse>> CreateAsync(CreateLocationRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LocationsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveLocation. Retrieves details of a single location. Specify "main" as the location ID to retrieve details of the main location.</summary>
    public Task<SquareResponse<RetrieveLocationResponse>> RetrieveAsync(string locationId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LocationsApi.Retrieve(locationId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateLocation. Updates a location.</summary>
    public Task<SquareResponse<UpdateLocationResponse>> UpdateAsync(string locationId, UpdateLocationRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LocationsApi.Update(locationId, request, _transport.Headers(requestOptions), cancellationToken));
}
