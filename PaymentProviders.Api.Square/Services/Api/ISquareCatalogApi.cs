using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareCatalogApi
{
    [Post("/v2/catalog/batch-delete")]
    Task<ApiResponse<BatchDeleteCatalogObjectsResponse>> BatchDeleteObjects([Body] BatchDeleteCatalogObjectsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/catalog/batch-retrieve")]
    Task<ApiResponse<BatchRetrieveCatalogObjectsResponse>> BatchRetrieveObjects([Body] BatchRetrieveCatalogObjectsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/catalog/batch-upsert")]
    Task<ApiResponse<BatchUpsertCatalogObjectsResponse>> BatchUpsertObjects([Body] BatchUpsertCatalogObjectsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/catalog/info")]
    Task<ApiResponse<CatalogInfoResponse>> Info([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/catalog/list")]
    Task<ApiResponse<ListCatalogResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/catalog/object")]
    Task<ApiResponse<UpsertCatalogObjectResponse>> UpsertObject([Body] UpsertCatalogObjectRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/catalog/object/{objectId}")]
    Task<ApiResponse<RetrieveCatalogObjectResponse>> RetrieveObject(string objectId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/catalog/object/{objectId}")]
    Task<ApiResponse<DeleteCatalogObjectResponse>> DeleteObject(string objectId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/catalog/search")]
    Task<ApiResponse<SearchCatalogObjectsResponse>> SearchObjects([Body] SearchCatalogObjectsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/catalog/search-catalog-items")]
    Task<ApiResponse<SearchCatalogItemsResponse>> SearchItems([Body] SearchCatalogItemsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/catalog/update-item-modifier-lists")]
    Task<ApiResponse<UpdateItemModifierListsResponse>> UpdateItemModifierLists([Body] UpdateItemModifierListsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/catalog/update-item-taxes")]
    Task<ApiResponse<UpdateItemTaxesResponse>> UpdateItemTaxes([Body] UpdateItemTaxesRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
