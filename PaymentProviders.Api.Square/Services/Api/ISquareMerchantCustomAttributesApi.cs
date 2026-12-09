using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareMerchantCustomAttributesApi
{
    [Get("/v2/merchants/custom-attribute-definitions")]
    Task<ApiResponse<ListMerchantCustomAttributeDefinitionsResponse>> ListDefinitions([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/merchants/custom-attribute-definitions")]
    Task<ApiResponse<CreateMerchantCustomAttributeDefinitionResponse>> CreateDefinition([Body] CreateMerchantCustomAttributeDefinitionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/merchants/custom-attribute-definitions/{key}")]
    Task<ApiResponse<RetrieveMerchantCustomAttributeDefinitionResponse>> RetrieveDefinition(string key, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/merchants/custom-attribute-definitions/{key}")]
    Task<ApiResponse<UpdateMerchantCustomAttributeDefinitionResponse>> UpdateDefinition(string key, [Body] UpdateMerchantCustomAttributeDefinitionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/merchants/custom-attribute-definitions/{key}")]
    Task<ApiResponse<DeleteMerchantCustomAttributeDefinitionResponse>> DeleteDefinition(string key, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/merchants/custom-attributes/bulk-delete")]
    Task<ApiResponse<BulkDeleteMerchantCustomAttributesResponse>> BulkDelete([Body] BulkDeleteMerchantCustomAttributesRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/merchants/custom-attributes/bulk-upsert")]
    Task<ApiResponse<BulkUpsertMerchantCustomAttributesResponse>> BulkUpsert([Body] BulkUpsertMerchantCustomAttributesRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/merchants/{merchantId}/custom-attributes")]
    Task<ApiResponse<ListMerchantCustomAttributesResponse>> List(string merchantId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/merchants/{merchantId}/custom-attributes/{key}")]
    Task<ApiResponse<RetrieveMerchantCustomAttributeResponse>> Retrieve(string merchantId, string key, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/merchants/{merchantId}/custom-attributes/{key}")]
    Task<ApiResponse<UpsertMerchantCustomAttributeResponse>> Upsert(string merchantId, string key, [Body] UpsertMerchantCustomAttributeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/merchants/{merchantId}/custom-attributes/{key}")]
    Task<ApiResponse<DeleteMerchantCustomAttributeResponse>> Delete(string merchantId, string key, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
