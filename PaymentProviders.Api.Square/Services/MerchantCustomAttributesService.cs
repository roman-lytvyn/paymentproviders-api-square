using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class MerchantCustomAttributesService
{
    private readonly SquareTransport _transport;

    internal MerchantCustomAttributesService(SquareTransport transport) => _transport = transport;

    /// <summary>ListMerchantCustomAttributeDefinitions. Lists the merchant-related custom attribute definitions that belong to a Square seller account. When all response pages are retrieved, the results include all custom attribute definitions that are visible to the requesting application, including those that are created by other applications and set to <c>VISIBILITY_READ_ONLY</c> or <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<ListMerchantCustomAttributeDefinitionsResponse>> ListDefinitionsAsync(MerchantCustomAttributesListDefinitionsOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantCustomAttributesApi.ListDefinitions(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateMerchantCustomAttributeDefinition. Creates a merchant-related custom attribute definition for a Square seller account. Use this endpoint to define a custom attribute that can be associated with a merchant connecting to your application. A custom attribute definition specifies the <c>key</c>, <c>visibility</c>, <c>schema</c>, and other properties for a custom attribute. After the definition is created, you can call UpsertMerchantCustomAttribute or BulkUpsertMerchantCustomAttributes to set the custom attribute for a merchant.</summary>
    public Task<SquareResponse<CreateMerchantCustomAttributeDefinitionResponse>> CreateDefinitionAsync(CreateMerchantCustomAttributeDefinitionRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantCustomAttributesApi.CreateDefinition(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveMerchantCustomAttributeDefinition. Retrieves a merchant-related custom attribute definition from a Square seller account. To retrieve a custom attribute definition created by another application, the <c>visibility</c> setting must be <c>VISIBILITY_READ_ONLY</c> or <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<RetrieveMerchantCustomAttributeDefinitionResponse>> RetrieveDefinitionAsync(string key, MerchantCustomAttributesRetrieveDefinitionOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantCustomAttributesApi.RetrieveDefinition(key, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateMerchantCustomAttributeDefinition. Updates a merchant-related custom attribute definition for a Square seller account. Use this endpoint to update the following fields: <c>name</c>, <c>description</c>, <c>visibility</c>, or the <c>schema</c> for a <c>Selection</c> data type. Only the definition owner can update a custom attribute definition.</summary>
    public Task<SquareResponse<UpdateMerchantCustomAttributeDefinitionResponse>> UpdateDefinitionAsync(string key, UpdateMerchantCustomAttributeDefinitionRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantCustomAttributesApi.UpdateDefinition(key, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteMerchantCustomAttributeDefinition. Deletes a merchant-related custom attribute definition from a Square seller account. Deleting a custom attribute definition also deletes the corresponding custom attribute from the merchant. Only the definition owner can delete a custom attribute definition.</summary>
    public Task<SquareResponse<DeleteMerchantCustomAttributeDefinitionResponse>> DeleteDefinitionAsync(string key, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantCustomAttributesApi.DeleteDefinition(key, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BulkDeleteMerchantCustomAttributes. Deletes custom attributes for a merchant as a bulk operation. To delete a custom attribute owned by another application, the <c>visibility</c> setting must be <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<BulkDeleteMerchantCustomAttributesResponse>> BulkDeleteAsync(BulkDeleteMerchantCustomAttributesRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantCustomAttributesApi.BulkDelete(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BulkUpsertMerchantCustomAttributes. Creates or updates custom attributes for a merchant as a bulk operation. Use this endpoint to set the value of one or more custom attributes for a merchant. A custom attribute is based on a custom attribute definition in a Square seller account, which is created using the CreateMerchantCustomAttributeDefinition endpoint. This <c>BulkUpsertMerchantCustomAttributes</c> endpoint accepts a map of 1 to 25 individual upsert requests and returns a map of individual upsert responses. Each upsert request has a unique ID and provides a merchant ID and custom attribute. Each upsert response is returned with the ID of the corresponding request. To create or update a custom attribute owned by another application, the <c>visibility</c> setting must be <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<BulkUpsertMerchantCustomAttributesResponse>> BulkUpsertAsync(BulkUpsertMerchantCustomAttributesRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantCustomAttributesApi.BulkUpsert(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>ListMerchantCustomAttributes. Lists the custom attributes associated with a merchant. You can use the <c>with_definitions</c> query parameter to also retrieve custom attribute definitions in the same call. When all response pages are retrieved, the results include all custom attributes that are visible to the requesting application, including those that are owned by other applications and set to <c>VISIBILITY_READ_ONLY</c> or <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<ListMerchantCustomAttributesResponse>> ListAsync(string merchantId, MerchantCustomAttributesListOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantCustomAttributesApi.List(merchantId, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveMerchantCustomAttribute. Retrieves a custom attribute associated with a merchant. You can use the <c>with_definition</c> query parameter to also retrieve the custom attribute definition in the same call. To retrieve a custom attribute owned by another application, the <c>visibility</c> setting must be <c>VISIBILITY_READ_ONLY</c> or <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<RetrieveMerchantCustomAttributeResponse>> RetrieveAsync(string merchantId, string key, MerchantCustomAttributesRetrieveOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantCustomAttributesApi.Retrieve(merchantId, key, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpsertMerchantCustomAttribute. Creates or updates a custom attribute for a merchant. Use this endpoint to set the value of a custom attribute for a specified merchant. A custom attribute is based on a custom attribute definition in a Square seller account, which is created using the CreateMerchantCustomAttributeDefinition endpoint. To create or update a custom attribute owned by another application, the <c>visibility</c> setting must be <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<UpsertMerchantCustomAttributeResponse>> UpsertAsync(string merchantId, string key, UpsertMerchantCustomAttributeRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantCustomAttributesApi.Upsert(merchantId, key, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteMerchantCustomAttribute. Deletes a custom attribute associated with a merchant. To delete a custom attribute owned by another application, the <c>visibility</c> setting must be <c>VISIBILITY_READ_WRITE_VALUES</c>.</summary>
    public Task<SquareResponse<DeleteMerchantCustomAttributeResponse>> DeleteAsync(string merchantId, string key, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantCustomAttributesApi.Delete(merchantId, key, _transport.Headers(requestOptions), cancellationToken));
}
