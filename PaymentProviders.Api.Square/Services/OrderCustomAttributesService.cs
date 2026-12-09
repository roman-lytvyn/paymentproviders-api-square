using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class OrderCustomAttributesService
{
    private readonly SquareTransport _transport;

    internal OrderCustomAttributesService(SquareTransport transport) => _transport = transport;

    /// <summary>ListOrderCustomAttributeDefinitions. Lists the order-related custom attribute definitions that belong to a Square seller account. When all response pages are retrieved, the results include all custom attribute definitions that are visible to the requesting application, including those that are created by other applications and set to <c>VISIBILITY_READ_ONLY</c> or <c>VISIBILITY_READ_WRITE_VALUES</c>. Note that seller-defined custom attributes (also known as custom fields) are always set to <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<ListOrderCustomAttributeDefinitionsResponse>> ListDefinitionsAsync(OrderCustomAttributesListDefinitionsOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrderCustomAttributesApi.ListDefinitions(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateOrderCustomAttributeDefinition. Creates an order-related custom attribute definition. Use this endpoint to define a custom attribute that can be associated with orders. After creating a custom attribute definition, you can set the custom attribute for orders in the Square seller account.</summary>
    public Task<SquareResponse<CreateOrderCustomAttributeDefinitionResponse>> CreateDefinitionAsync(CreateOrderCustomAttributeDefinitionRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrderCustomAttributesApi.CreateDefinition(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveOrderCustomAttributeDefinition. Retrieves an order-related custom attribute definition from a Square seller account. To retrieve a custom attribute definition created by another application, the <c>visibility</c> setting must be <c>VISIBILITY_READ_ONLY</c> or <c>VISIBILITY_READ_WRITE_VALUES</c>. Note that seller-defined custom attributes (also known as custom fields) are always set to <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<RetrieveOrderCustomAttributeDefinitionResponse>> RetrieveDefinitionAsync(string key, OrderCustomAttributesRetrieveDefinitionOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrderCustomAttributesApi.RetrieveDefinition(key, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateOrderCustomAttributeDefinition. Updates an order-related custom attribute definition for a Square seller account. Only the definition owner can update a custom attribute definition. Note that sellers can view all custom attributes in exported customer data, including those set to <c>VISIBILITY_HIDDEN</c>.</summary>
    public Task<SquareResponse<UpdateOrderCustomAttributeDefinitionResponse>> UpdateDefinitionAsync(string key, UpdateOrderCustomAttributeDefinitionRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrderCustomAttributesApi.UpdateDefinition(key, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteOrderCustomAttributeDefinition. Deletes an order-related custom attribute definition from a Square seller account. Only the definition owner can delete a custom attribute definition.</summary>
    public Task<SquareResponse<DeleteOrderCustomAttributeDefinitionResponse>> DeleteDefinitionAsync(string key, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrderCustomAttributesApi.DeleteDefinition(key, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BulkDeleteOrderCustomAttributes. Deletes order custom attributes as a bulk operation. Use this endpoint to delete one or more custom attributes from one or more orders. A custom attribute is based on a custom attribute definition in a Square seller account. (To create a custom attribute definition, use the CreateOrderCustomAttributeDefinition endpoint.) This <c>BulkDeleteOrderCustomAttributes</c> endpoint accepts a map of 1 to 25 individual delete requests and returns a map of individual delete responses. Each delete request has a unique ID and provides an order ID and custom attribute. Each delete response is returned with the ID of the corresponding request. To delete a custom attribute owned by another application, the <c>visibility</c> setting must be <c>VISIBILITY_READ_WRITE_VALUES</c>. Note that seller-defined custom attributes (also known as custom fields) are always set to <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<BulkDeleteOrderCustomAttributesResponse>> BulkDeleteAsync(BulkDeleteOrderCustomAttributesRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrderCustomAttributesApi.BulkDelete(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BulkUpsertOrderCustomAttributes. Creates or updates order custom attributes as a bulk operation. Use this endpoint to delete one or more custom attributes from one or more orders. A custom attribute is based on a custom attribute definition in a Square seller account. (To create a custom attribute definition, use the CreateOrderCustomAttributeDefinition endpoint.) This <c>BulkUpsertOrderCustomAttributes</c> endpoint accepts a map of 1 to 25 individual upsert requests and returns a map of individual upsert responses. Each upsert request has a unique ID and provides an order ID and custom attribute. Each upsert response is returned with the ID of the corresponding request. To create or update a custom attribute owned by another application, the <c>visibility</c> setting must be <c>VISIBILITY_READ_WRITE_VALUES</c>. Note that seller-defined custom attributes (also known as custom fields) are always set to <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<BulkUpsertOrderCustomAttributesResponse>> BulkUpsertAsync(BulkUpsertOrderCustomAttributesRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrderCustomAttributesApi.BulkUpsert(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>ListOrderCustomAttributes. Lists the custom attributes associated with an order. You can use the <c>with_definitions</c> query parameter to also retrieve custom attribute definitions in the same call. When all response pages are retrieved, the results include all custom attributes that are visible to the requesting application, including those that are owned by other applications and set to <c>VISIBILITY_READ_ONLY</c> or <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<ListOrderCustomAttributesResponse>> ListAsync(string orderId, OrderCustomAttributesListOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrderCustomAttributesApi.List(orderId, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveOrderCustomAttribute. Retrieves a custom attribute associated with an order. You can use the <c>with_definition</c> query parameter to also retrieve the custom attribute definition in the same call. To retrieve a custom attribute owned by another application, the <c>visibility</c> setting must be <c>VISIBILITY_READ_ONLY</c> or <c>VISIBILITY_READ_WRITE_VALUES</c>. Note that seller-defined custom attributes also known as custom fields) are always set to <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<RetrieveOrderCustomAttributeResponse>> RetrieveAsync(string orderId, string customAttributeKey, OrderCustomAttributesRetrieveOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrderCustomAttributesApi.Retrieve(orderId, customAttributeKey, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpsertOrderCustomAttribute. Creates or updates a custom attribute for an order. Use this endpoint to set the value of a custom attribute for a specific order. A custom attribute is based on a custom attribute definition in a Square seller account. (To create a custom attribute definition, use the CreateOrderCustomAttributeDefinition endpoint.) To create or update a custom attribute owned by another application, the <c>visibility</c> setting must be <c>VISIBILITY_READ_WRITE_VALUES</c>. Note that seller-defined custom attributes (also known as custom fields) are always set to <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<UpsertOrderCustomAttributeResponse>> UpsertAsync(string orderId, string customAttributeKey, UpsertOrderCustomAttributeRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrderCustomAttributesApi.Upsert(orderId, customAttributeKey, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteOrderCustomAttribute. Deletes a custom attribute associated with a customer profile. To delete a custom attribute owned by another application, the <c>visibility</c> setting must be <c>VISIBILITY_READ_WRITE_VALUES</c>. Note that seller-defined custom attributes (also known as custom fields) are always set to <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<DeleteOrderCustomAttributeResponse>> DeleteAsync(string orderId, string customAttributeKey, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrderCustomAttributesApi.Delete(orderId, customAttributeKey, _transport.Headers(requestOptions), cancellationToken));
}
