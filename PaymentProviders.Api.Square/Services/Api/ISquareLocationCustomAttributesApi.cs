using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareLocationCustomAttributesApi
{
    [Get("/v2/locations/custom-attribute-definitions")]
    Task<ApiResponse<ListLocationCustomAttributeDefinitionsResponse>> ListDefinitions([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/locations/custom-attribute-definitions")]
    Task<ApiResponse<CreateLocationCustomAttributeDefinitionResponse>> CreateDefinition([Body] CreateLocationCustomAttributeDefinitionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/locations/custom-attribute-definitions/{key}")]
    Task<ApiResponse<RetrieveLocationCustomAttributeDefinitionResponse>> RetrieveDefinition(string key, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/locations/custom-attribute-definitions/{key}")]
    Task<ApiResponse<UpdateLocationCustomAttributeDefinitionResponse>> UpdateDefinition(string key, [Body] UpdateLocationCustomAttributeDefinitionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/locations/custom-attribute-definitions/{key}")]
    Task<ApiResponse<DeleteLocationCustomAttributeDefinitionResponse>> DeleteDefinition(string key, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/locations/custom-attributes/bulk-delete")]
    Task<ApiResponse<BulkDeleteLocationCustomAttributesResponse>> BulkDelete([Body] BulkDeleteLocationCustomAttributesRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/locations/custom-attributes/bulk-upsert")]
    Task<ApiResponse<BulkUpsertLocationCustomAttributesResponse>> BulkUpsert([Body] BulkUpsertLocationCustomAttributesRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/locations/{locationId}/custom-attributes")]
    Task<ApiResponse<ListLocationCustomAttributesResponse>> List(string locationId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/locations/{locationId}/custom-attributes/{key}")]
    Task<ApiResponse<RetrieveLocationCustomAttributeResponse>> Retrieve(string locationId, string key, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/locations/{locationId}/custom-attributes/{key}")]
    Task<ApiResponse<UpsertLocationCustomAttributeResponse>> Upsert(string locationId, string key, [Body] UpsertLocationCustomAttributeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/locations/{locationId}/custom-attributes/{key}")]
    Task<ApiResponse<DeleteLocationCustomAttributeResponse>> Delete(string locationId, string key, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
