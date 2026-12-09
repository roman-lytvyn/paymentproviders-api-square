using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class LocationCustomAttributesService
{
    private readonly SquareTransport _transport;

    internal LocationCustomAttributesService(SquareTransport transport) => _transport = transport;

    /// <summary>ListLocationCustomAttributeDefinitions. Lists the location-related custom attribute definitions that belong to a Square seller account. When all response pages are retrieved, the results include all custom attribute definitions that are visible to the requesting application, including those that are created by other applications and set to <c>VISIBILITY_READ_ONLY</c> or <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<ListLocationCustomAttributeDefinitionsResponse>> ListDefinitionsAsync(LocationCustomAttributesListDefinitionsOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LocationCustomAttributesApi.ListDefinitions(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateLocationCustomAttributeDefinition. Creates a location-related custom attribute definition for a Square seller account. Use this endpoint to define a custom attribute that can be associated with locations. A custom attribute definition specifies the <c>key</c>, <c>visibility</c>, <c>schema</c>, and other properties for a custom attribute. After the definition is created, you can call UpsertLocationCustomAttribute or BulkUpsertLocationCustomAttributes to set the custom attribute for locations.</summary>
    public Task<SquareResponse<CreateLocationCustomAttributeDefinitionResponse>> CreateDefinitionAsync(CreateLocationCustomAttributeDefinitionRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LocationCustomAttributesApi.CreateDefinition(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveLocationCustomAttributeDefinition. Retrieves a location-related custom attribute definition from a Square seller account. To retrieve a custom attribute definition created by another application, the <c>visibility</c> setting must be <c>VISIBILITY_READ_ONLY</c> or <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<RetrieveLocationCustomAttributeDefinitionResponse>> RetrieveDefinitionAsync(string key, LocationCustomAttributesRetrieveDefinitionOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LocationCustomAttributesApi.RetrieveDefinition(key, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateLocationCustomAttributeDefinition. Updates a location-related custom attribute definition for a Square seller account. Use this endpoint to update the following fields: <c>name</c>, <c>description</c>, <c>visibility</c>, or the <c>schema</c> for a <c>Selection</c> data type. Only the definition owner can update a custom attribute definition.</summary>
    public Task<SquareResponse<UpdateLocationCustomAttributeDefinitionResponse>> UpdateDefinitionAsync(string key, UpdateLocationCustomAttributeDefinitionRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LocationCustomAttributesApi.UpdateDefinition(key, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteLocationCustomAttributeDefinition. Deletes a location-related custom attribute definition from a Square seller account. Deleting a custom attribute definition also deletes the corresponding custom attribute from all locations. Only the definition owner can delete a custom attribute definition.</summary>
    public Task<SquareResponse<DeleteLocationCustomAttributeDefinitionResponse>> DeleteDefinitionAsync(string key, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LocationCustomAttributesApi.DeleteDefinition(key, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BulkDeleteLocationCustomAttributes. Deletes custom attributes for locations as a bulk operation. To delete a custom attribute owned by another application, the <c>visibility</c> setting must be <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<BulkDeleteLocationCustomAttributesResponse>> BulkDeleteAsync(BulkDeleteLocationCustomAttributesRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LocationCustomAttributesApi.BulkDelete(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BulkUpsertLocationCustomAttributes. Creates or updates custom attributes for locations as a bulk operation. Use this endpoint to set the value of one or more custom attributes for one or more locations. A custom attribute is based on a custom attribute definition in a Square seller account, which is created using the CreateLocationCustomAttributeDefinition endpoint. This <c>BulkUpsertLocationCustomAttributes</c> endpoint accepts a map of 1 to 25 individual upsert requests and returns a map of individual upsert responses. Each upsert request has a unique ID and provides a location ID and custom attribute. Each upsert response is returned with the ID of the corresponding request. To create or update a custom attribute owned by another application, the <c>visibility</c> setting must be <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<BulkUpsertLocationCustomAttributesResponse>> BulkUpsertAsync(BulkUpsertLocationCustomAttributesRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LocationCustomAttributesApi.BulkUpsert(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>ListLocationCustomAttributes. Lists the custom attributes associated with a location. You can use the <c>with_definitions</c> query parameter to also retrieve custom attribute definitions in the same call. When all response pages are retrieved, the results include all custom attributes that are visible to the requesting application, including those that are owned by other applications and set to <c>VISIBILITY_READ_ONLY</c> or <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<ListLocationCustomAttributesResponse>> ListAsync(string locationId, LocationCustomAttributesListOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LocationCustomAttributesApi.List(locationId, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveLocationCustomAttribute. Retrieves a custom attribute associated with a location. You can use the <c>with_definition</c> query parameter to also retrieve the custom attribute definition in the same call. To retrieve a custom attribute owned by another application, the <c>visibility</c> setting must be <c>VISIBILITY_READ_ONLY</c> or <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<RetrieveLocationCustomAttributeResponse>> RetrieveAsync(string locationId, string key, LocationCustomAttributesRetrieveOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LocationCustomAttributesApi.Retrieve(locationId, key, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpsertLocationCustomAttribute. Creates or updates a custom attribute for a location. Use this endpoint to set the value of a custom attribute for a specified location. A custom attribute is based on a custom attribute definition in a Square seller account, which is created using the CreateLocationCustomAttributeDefinition endpoint. To create or update a custom attribute owned by another application, the <c>visibility</c> setting must be <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<UpsertLocationCustomAttributeResponse>> UpsertAsync(string locationId, string key, UpsertLocationCustomAttributeRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LocationCustomAttributesApi.Upsert(locationId, key, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteLocationCustomAttribute. Deletes a custom attribute associated with a location. To delete a custom attribute owned by another application, the <c>visibility</c> setting must be <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<DeleteLocationCustomAttributeResponse>> DeleteAsync(string locationId, string key, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LocationCustomAttributesApi.Delete(locationId, key, _transport.Headers(requestOptions), cancellationToken));
}
