using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class CustomerCustomAttributesService
{
    private readonly SquareTransport _transport;

    internal CustomerCustomAttributesService(SquareTransport transport) => _transport = transport;

    /// <summary>ListCustomerCustomAttributeDefinitions. Lists the customer-related custom attribute definitions that belong to a Square seller account. When all response pages are retrieved, the results include all custom attribute definitions that are visible to the requesting application, including those that are created by other applications and set to <c>VISIBILITY_READ_ONLY</c> or <c>VISIBILITY_READ_WRITE_VALUES</c>. Note that seller-defined custom attributes (also known as custom fields) are always set to <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<ListCustomerCustomAttributeDefinitionsResponse>> ListDefinitionsAsync(CustomerCustomAttributesListDefinitionsOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerCustomAttributesApi.ListDefinitions(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateCustomerCustomAttributeDefinition. Creates a customer-related custom attribute definition for a Square seller account. Use this endpoint to define a custom attribute that can be associated with customer profiles. A custom attribute definition specifies the <c>key</c>, <c>visibility</c>, <c>schema</c>, and other properties for a custom attribute. After the definition is created, you can call UpsertCustomerCustomAttribute or BulkUpsertCustomerCustomAttributes to set the custom attribute for customer profiles in the seller's Customer Directory. Sellers can view all custom attributes in exported customer data, including those set to <c>VISIBILITY_HIDDEN</c>.</summary>
    public Task<SquareResponse<CreateCustomerCustomAttributeDefinitionResponse>> CreateDefinitionAsync(CreateCustomerCustomAttributeDefinitionRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerCustomAttributesApi.CreateDefinition(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveCustomerCustomAttributeDefinition. Retrieves a customer-related custom attribute definition from a Square seller account. To retrieve a custom attribute definition created by another application, the <c>visibility</c> setting must be <c>VISIBILITY_READ_ONLY</c> or <c>VISIBILITY_READ_WRITE_VALUES</c>. Note that seller-defined custom attributes (also known as custom fields) are always set to <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<RetrieveCustomerCustomAttributeDefinitionResponse>> RetrieveDefinitionAsync(string key, CustomerCustomAttributesRetrieveDefinitionOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerCustomAttributesApi.RetrieveDefinition(key, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateCustomerCustomAttributeDefinition. Updates a customer-related custom attribute definition for a Square seller account. Use this endpoint to update the following fields: <c>name</c>, <c>description</c>, <c>visibility</c>, or the <c>schema</c> for a <c>Selection</c> data type. Only the definition owner can update a custom attribute definition. Note that sellers can view all custom attributes in exported customer data, including those set to <c>VISIBILITY_HIDDEN</c>.</summary>
    public Task<SquareResponse<UpdateCustomerCustomAttributeDefinitionResponse>> UpdateDefinitionAsync(string key, UpdateCustomerCustomAttributeDefinitionRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerCustomAttributesApi.UpdateDefinition(key, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteCustomerCustomAttributeDefinition. Deletes a customer-related custom attribute definition from a Square seller account. Deleting a custom attribute definition also deletes the corresponding custom attribute from all customer profiles in the seller's Customer Directory. Only the definition owner can delete a custom attribute definition.</summary>
    public Task<SquareResponse<DeleteCustomerCustomAttributeDefinitionResponse>> DeleteDefinitionAsync(string key, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerCustomAttributesApi.DeleteDefinition(key, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BulkUpsertCustomerCustomAttributes. Creates or updates custom attributes for customer profiles as a bulk operation. Use this endpoint to set the value of one or more custom attributes for one or more customer profiles. A custom attribute is based on a custom attribute definition in a Square seller account, which is created using the CreateCustomerCustomAttributeDefinition endpoint. This <c>BulkUpsertCustomerCustomAttributes</c> endpoint accepts a map of 1 to 25 individual upsert requests and returns a map of individual upsert responses. Each upsert request has a unique ID and provides a customer ID and custom attribute. Each upsert response is returned with the ID of the corresponding request. To create or update a custom attribute owned by another application, the <c>visibility</c> setting must be <c>VISIBILITY_READ_WRITE_VALUES</c>. Note that seller-defined custom attributes (also known as custom fields) are always set to <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<BulkUpsertCustomerCustomAttributesResponse>> BulkUpsertAsync(BulkUpsertCustomerCustomAttributesRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerCustomAttributesApi.BulkUpsert(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>ListCustomerCustomAttributes. Lists the custom attributes associated with a customer profile. You can use the <c>with_definitions</c> query parameter to also retrieve custom attribute definitions in the same call. When all response pages are retrieved, the results include all custom attributes that are visible to the requesting application, including those that are owned by other applications and set to <c>VISIBILITY_READ_ONLY</c> or <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<ListCustomerCustomAttributesResponse>> ListAsync(string customerId, CustomerCustomAttributesListOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerCustomAttributesApi.List(customerId, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveCustomerCustomAttribute. Retrieves a custom attribute associated with a customer profile. You can use the <c>with_definition</c> query parameter to also retrieve the custom attribute definition in the same call. To retrieve a custom attribute owned by another application, the <c>visibility</c> setting must be <c>VISIBILITY_READ_ONLY</c> or <c>VISIBILITY_READ_WRITE_VALUES</c>. Note that seller-defined custom attributes (also known as custom fields) are always set to <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<RetrieveCustomerCustomAttributeResponse>> RetrieveAsync(string customerId, string key, CustomerCustomAttributesRetrieveOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerCustomAttributesApi.Retrieve(customerId, key, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpsertCustomerCustomAttribute. Creates or updates a custom attribute for a customer profile. Use this endpoint to set the value of a custom attribute for a specified customer profile. A custom attribute is based on a custom attribute definition in a Square seller account, which is created using the CreateCustomerCustomAttributeDefinition endpoint. To create or update a custom attribute owned by another application, the <c>visibility</c> setting must be <c>VISIBILITY_READ_WRITE_VALUES</c>. Note that seller-defined custom attributes (also known as custom fields) are always set to <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<UpsertCustomerCustomAttributeResponse>> UpsertAsync(string customerId, string key, UpsertCustomerCustomAttributeRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerCustomAttributesApi.Upsert(customerId, key, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteCustomerCustomAttribute. Deletes a custom attribute associated with a customer profile. To delete a custom attribute owned by another application, the <c>visibility</c> setting must be <c>VISIBILITY_READ_WRITE_VALUES</c>. Note that seller-defined custom attributes (also known as custom fields) are always set to <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<DeleteCustomerCustomAttributeResponse>> DeleteAsync(string customerId, string key, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerCustomAttributesApi.Delete(customerId, key, _transport.Headers(requestOptions), cancellationToken));
}
