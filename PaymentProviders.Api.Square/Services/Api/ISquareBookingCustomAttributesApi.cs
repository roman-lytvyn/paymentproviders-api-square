using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareBookingCustomAttributesApi
{
    [Get("/v2/bookings/custom-attribute-definitions")]
    Task<ApiResponse<ListBookingCustomAttributeDefinitionsResponse>> ListDefinitions([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/bookings/custom-attribute-definitions")]
    Task<ApiResponse<CreateBookingCustomAttributeDefinitionResponse>> CreateDefinition([Body] CreateBookingCustomAttributeDefinitionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/bookings/custom-attribute-definitions/{key}")]
    Task<ApiResponse<RetrieveBookingCustomAttributeDefinitionResponse>> RetrieveDefinition(string key, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/bookings/custom-attribute-definitions/{key}")]
    Task<ApiResponse<UpdateBookingCustomAttributeDefinitionResponse>> UpdateDefinition(string key, [Body] UpdateBookingCustomAttributeDefinitionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/bookings/custom-attribute-definitions/{key}")]
    Task<ApiResponse<DeleteBookingCustomAttributeDefinitionResponse>> DeleteDefinition(string key, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/bookings/custom-attributes/bulk-delete")]
    Task<ApiResponse<BulkDeleteBookingCustomAttributesResponse>> BulkDelete([Body] BulkDeleteBookingCustomAttributesRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/bookings/custom-attributes/bulk-upsert")]
    Task<ApiResponse<BulkUpsertBookingCustomAttributesResponse>> BulkUpsert([Body] BulkUpsertBookingCustomAttributesRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/bookings/{bookingId}/custom-attributes")]
    Task<ApiResponse<ListBookingCustomAttributesResponse>> List(string bookingId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/bookings/{bookingId}/custom-attributes/{key}")]
    Task<ApiResponse<RetrieveBookingCustomAttributeResponse>> Retrieve(string bookingId, string key, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/bookings/{bookingId}/custom-attributes/{key}")]
    Task<ApiResponse<UpsertBookingCustomAttributeResponse>> Upsert(string bookingId, string key, [Body] UpsertBookingCustomAttributeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/bookings/{bookingId}/custom-attributes/{key}")]
    Task<ApiResponse<DeleteBookingCustomAttributeResponse>> Delete(string bookingId, string key, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
