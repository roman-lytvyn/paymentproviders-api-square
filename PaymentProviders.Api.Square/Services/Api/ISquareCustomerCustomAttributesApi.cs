using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareCustomerCustomAttributesApi
{
    [Get("/v2/customers/custom-attribute-definitions")]
    Task<ApiResponse<ListCustomerCustomAttributeDefinitionsResponse>> ListDefinitions([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/customers/custom-attribute-definitions")]
    Task<ApiResponse<CreateCustomerCustomAttributeDefinitionResponse>> CreateDefinition([Body] CreateCustomerCustomAttributeDefinitionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/customers/custom-attribute-definitions/{key}")]
    Task<ApiResponse<RetrieveCustomerCustomAttributeDefinitionResponse>> RetrieveDefinition(string key, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/customers/custom-attribute-definitions/{key}")]
    Task<ApiResponse<UpdateCustomerCustomAttributeDefinitionResponse>> UpdateDefinition(string key, [Body] UpdateCustomerCustomAttributeDefinitionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/customers/custom-attribute-definitions/{key}")]
    Task<ApiResponse<DeleteCustomerCustomAttributeDefinitionResponse>> DeleteDefinition(string key, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/customers/custom-attributes/bulk-upsert")]
    Task<ApiResponse<BulkUpsertCustomerCustomAttributesResponse>> BulkUpsert([Body] BulkUpsertCustomerCustomAttributesRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/customers/{customerId}/custom-attributes")]
    Task<ApiResponse<ListCustomerCustomAttributesResponse>> List(string customerId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/customers/{customerId}/custom-attributes/{key}")]
    Task<ApiResponse<RetrieveCustomerCustomAttributeResponse>> Retrieve(string customerId, string key, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/customers/{customerId}/custom-attributes/{key}")]
    Task<ApiResponse<UpsertCustomerCustomAttributeResponse>> Upsert(string customerId, string key, [Body] UpsertCustomerCustomAttributeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/customers/{customerId}/custom-attributes/{key}")]
    Task<ApiResponse<DeleteCustomerCustomAttributeResponse>> Delete(string customerId, string key, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
