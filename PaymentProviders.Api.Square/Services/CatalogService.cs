using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class CatalogService
{
    private readonly SquareTransport _transport;

    internal CatalogService(SquareTransport transport) => _transport = transport;

    /// <summary>BatchDeleteCatalogObjects. Deletes a set of CatalogItems based on the provided list of target IDs and returns a set of successfully deleted IDs in the response. Deletion is a cascading event such that all children of the targeted object are also deleted. For example, deleting a CatalogItem will also delete all of its CatalogItemVariation children. <c>BatchDeleteCatalogObjects</c> succeeds even if only a portion of the targeted IDs can be deleted. The response will only include IDs that were actually deleted. To ensure consistency, only one delete request is processed at a time per seller account. While one (batch or non-batch) delete request is being processed, other (batched and non-batched) delete requests are rejected with the <c>429</c> error code.</summary>
    public Task<SquareResponse<BatchDeleteCatalogObjectsResponse>> BatchDeleteObjectsAsync(BatchDeleteCatalogObjectsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CatalogApi.BatchDeleteObjects(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BatchRetrieveCatalogObjects. Returns a set of objects based on the provided ID. Each CatalogItem returned in the set includes all of its child information including: all of its CatalogItemVariation objects, references to its CatalogModifierList objects, and the ids of any CatalogTax objects that apply to it.</summary>
    public Task<SquareResponse<BatchRetrieveCatalogObjectsResponse>> BatchRetrieveObjectsAsync(BatchRetrieveCatalogObjectsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CatalogApi.BatchRetrieveObjects(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BatchUpsertCatalogObjects. Creates or updates up to 10,000 target objects based on the provided list of objects. The target objects are grouped into batches and each batch is inserted/updated in an all-or-nothing manner. If an object within a batch is malformed in some way, or violates a database constraint, the entire batch containing that item will be disregarded. However, other batches in the same request may still succeed. Each batch may contain up to 1,000 objects, and batches will be processed in order as long as the total object count for the request (items, variations, modifier lists, discounts, and taxes) is no more than 10,000. This endpoint uses full-replacement semantics. The client must send the complete object, and any field absent from the request is interpreted as an intentional clear. This logic applies to nested objects as well. For example, omitting inlined children like variations will delete them. To ensure consistency, only one update request is processed at a time per seller account. While one (batch or non-batch) update request is being processed, other (batched and non-batched) update requests are rejected with the <c>429</c> error code. Prefer batching related changes into a single call rather than issuing many small writes, since each write acquires the lock separately and parallel writes to the same seller will contend with each other, producing <c>429</c> errors.</summary>
    public Task<SquareResponse<BatchUpsertCatalogObjectsResponse>> BatchUpsertObjectsAsync(BatchUpsertCatalogObjectsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CatalogApi.BatchUpsertObjects(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CatalogInfo. Retrieves information about the Square Catalog API, such as batch size limits that can be used by the <c>BatchUpsertCatalogObjects</c> endpoint.</summary>
    public Task<SquareResponse<CatalogInfoResponse>> InfoAsync(SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CatalogApi.Info(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>ListCatalog. Returns a list of all CatalogObjects of the specified types in the catalog. The <c>types</c> parameter is specified as a comma-separated list of the CatalogObjectType values, for example, "<c>ITEM</c>, <c>ITEM_VARIATION</c>, <c>MODIFIER</c>, <c>MODIFIER_LIST</c>, <c>CATEGORY</c>, <c>DISCOUNT</c>, <c>TAX</c>, <c>IMAGE</c>". Always specify <c>types</c> explicitly. When upgrading to a newer API version, omitting <c>types</c> may cause new object types to appear in results that were not returned under the previous version. __Important:__ ListCatalog does not return deleted catalog items. To retrieve deleted catalog items, use SearchCatalogObjects and set the <c>include_deleted_objects</c> attribute value to <c>true</c>.</summary>
    public Task<SquareResponse<ListCatalogResponse>> ListAsync(CatalogListOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CatalogApi.List(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpsertCatalogObject. Creates a new or updates the specified CatalogObject. This endpoint uses full-replacement semantics. The client must send the complete object, and any field absent from the request is interpreted as an intentional clear. This logic applies to nested objects as well. For example, omitting inlined children like variations will delete them. To ensure consistency, only one update request is processed at a time per seller account. While one (batch or non-batch) update request is being processed, other (batched and non-batched) update requests are rejected with the <c>429</c> error code.</summary>
    public Task<SquareResponse<UpsertCatalogObjectResponse>> UpsertObjectAsync(UpsertCatalogObjectRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CatalogApi.UpsertObject(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveCatalogObject. Returns a single CatalogItem as a CatalogObject based on the provided ID. The returned object includes all of the relevant CatalogItem information including: CatalogItemVariation children, references to its CatalogModifierList objects, and the ids of any CatalogTax objects that apply to it.</summary>
    public Task<SquareResponse<RetrieveCatalogObjectResponse>> RetrieveObjectAsync(string objectId, CatalogRetrieveObjectOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CatalogApi.RetrieveObject(objectId, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteCatalogObject. Deletes a single CatalogObject based on the provided ID and returns the set of successfully deleted IDs in the response. Deletion is a cascading event such that all children of the targeted object are also deleted. For example, deleting a CatalogItem will also delete all of its CatalogItemVariation children. To ensure consistency, only one delete request is processed at a time per seller account. While one (batch or non-batch) delete request is being processed, other (batched and non-batched) delete requests are rejected with the <c>429</c> error code.</summary>
    public Task<SquareResponse<DeleteCatalogObjectResponse>> DeleteObjectAsync(string objectId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CatalogApi.DeleteObject(objectId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>SearchCatalogObjects. Searches for CatalogObject of any type by matching supported search attribute values, excluding custom attribute values on items or item variations, against one or more of the specified query filters. This (<c>SearchCatalogObjects</c>) endpoint differs from the SearchCatalogItems endpoint in the following aspects: - <c>SearchCatalogItems</c> can only search for items or item variations, whereas <c>SearchCatalogObjects</c> can search for any type of catalog objects. - <c>SearchCatalogItems</c> supports the custom attribute query filters to return items or item variations that contain custom attribute values, where <c>SearchCatalogObjects</c> does not. - <c>SearchCatalogItems</c> does not support the <c>include_deleted_objects</c> filter to search for deleted items or item variations, whereas <c>SearchCatalogObjects</c> does. - The both endpoints have different call conventions, including the query filter formats. The <c>object_types</c> parameter is specified as a list of CatalogObjectType values. Always specify <c>object_types</c> explicitly. When upgrading to a newer API version, omitting <c>object_types</c> may cause new object types to appear in results that were not returned under the previous version.</summary>
    public Task<SquareResponse<SearchCatalogObjectsResponse>> SearchObjectsAsync(SearchCatalogObjectsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CatalogApi.SearchObjects(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>SearchCatalogItems. Searches for catalog items or item variations by matching supported search attribute values, including custom attribute values, against one or more of the specified query filters. This (<c>SearchCatalogItems</c>) endpoint differs from the SearchCatalogObjects endpoint in the following aspects: - <c>SearchCatalogItems</c> can only search for items or item variations, whereas <c>SearchCatalogObjects</c> can search for any type of catalog objects. - <c>SearchCatalogItems</c> supports the custom attribute query filters to return items or item variations that contain custom attribute values, where <c>SearchCatalogObjects</c> does not. - <c>SearchCatalogItems</c> does not support the <c>include_deleted_objects</c> filter to search for deleted items or item variations, whereas <c>SearchCatalogObjects</c> does. - The both endpoints use different call conventions, including the query filter formats.</summary>
    public Task<SquareResponse<SearchCatalogItemsResponse>> SearchItemsAsync(SearchCatalogItemsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CatalogApi.SearchItems(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateItemModifierLists. Updates the CatalogModifierList objects that apply to the targeted CatalogItem without having to perform an upsert on the entire item.</summary>
    public Task<SquareResponse<UpdateItemModifierListsResponse>> UpdateItemModifierListsAsync(UpdateItemModifierListsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CatalogApi.UpdateItemModifierLists(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateItemTaxes. Updates the CatalogTax objects that apply to the targeted CatalogItem without having to perform an upsert on the entire item.</summary>
    public Task<SquareResponse<UpdateItemTaxesResponse>> UpdateItemTaxesAsync(UpdateItemTaxesRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CatalogApi.UpdateItemTaxes(request, _transport.Headers(requestOptions), cancellationToken));
}
