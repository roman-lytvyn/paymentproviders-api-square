using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareOrderCustomAttributesApi
{
    [Get("/v2/orders/custom-attribute-definitions")]
    Task<ApiResponse<ListOrderCustomAttributeDefinitionsResponse>> ListDefinitions([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/orders/custom-attribute-definitions")]
    Task<ApiResponse<CreateOrderCustomAttributeDefinitionResponse>> CreateDefinition([Body] CreateOrderCustomAttributeDefinitionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/orders/custom-attribute-definitions/{key}")]
    Task<ApiResponse<RetrieveOrderCustomAttributeDefinitionResponse>> RetrieveDefinition(string key, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/orders/custom-attribute-definitions/{key}")]
    Task<ApiResponse<UpdateOrderCustomAttributeDefinitionResponse>> UpdateDefinition(string key, [Body] UpdateOrderCustomAttributeDefinitionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/orders/custom-attribute-definitions/{key}")]
    Task<ApiResponse<DeleteOrderCustomAttributeDefinitionResponse>> DeleteDefinition(string key, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/orders/custom-attributes/bulk-delete")]
    Task<ApiResponse<BulkDeleteOrderCustomAttributesResponse>> BulkDelete([Body] BulkDeleteOrderCustomAttributesRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/orders/custom-attributes/bulk-upsert")]
    Task<ApiResponse<BulkUpsertOrderCustomAttributesResponse>> BulkUpsert([Body] BulkUpsertOrderCustomAttributesRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/orders/{orderId}/custom-attributes")]
    Task<ApiResponse<ListOrderCustomAttributesResponse>> List(string orderId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/orders/{orderId}/custom-attributes/{customAttributeKey}")]
    Task<ApiResponse<RetrieveOrderCustomAttributeResponse>> Retrieve(string orderId, string customAttributeKey, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/orders/{orderId}/custom-attributes/{customAttributeKey}")]
    Task<ApiResponse<UpsertOrderCustomAttributeResponse>> Upsert(string orderId, string customAttributeKey, [Body] UpsertOrderCustomAttributeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/orders/{orderId}/custom-attributes/{customAttributeKey}")]
    Task<ApiResponse<DeleteOrderCustomAttributeResponse>> Delete(string orderId, string customAttributeKey, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
