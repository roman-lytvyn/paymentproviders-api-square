using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class BookingCustomAttributesService
{
    private readonly SquareTransport _transport;

    internal BookingCustomAttributesService(SquareTransport transport) => _transport = transport;

    /// <summary>ListBookingCustomAttributeDefinitions. Get all bookings custom attribute definitions. To call this endpoint with buyer-level permissions, set <c>APPOINTMENTS_READ</c> for the OAuth scope. To call this endpoint with seller-level permissions, set <c>APPOINTMENTS_ALL_READ</c> and <c>APPOINTMENTS_READ</c> for the OAuth scope.</summary>
    public Task<SquareResponse<ListBookingCustomAttributeDefinitionsResponse>> ListDefinitionsAsync(BookingCustomAttributesListDefinitionsOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingCustomAttributesApi.ListDefinitions(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateBookingCustomAttributeDefinition. Creates a bookings custom attribute definition. To call this endpoint with buyer-level permissions, set <c>APPOINTMENTS_WRITE</c> for the OAuth scope. To call this endpoint with seller-level permissions, set <c>APPOINTMENTS_ALL_WRITE</c> and <c>APPOINTMENTS_WRITE</c> for the OAuth scope. For calls to this endpoint with seller-level permissions to succeed, the seller must have subscribed to *Appointments Plus* or *Appointments Premium*.</summary>
    public Task<SquareResponse<CreateBookingCustomAttributeDefinitionResponse>> CreateDefinitionAsync(CreateBookingCustomAttributeDefinitionRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingCustomAttributesApi.CreateDefinition(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveBookingCustomAttributeDefinition. Retrieves a bookings custom attribute definition. To call this endpoint with buyer-level permissions, set <c>APPOINTMENTS_READ</c> for the OAuth scope. To call this endpoint with seller-level permissions, set <c>APPOINTMENTS_ALL_READ</c> and <c>APPOINTMENTS_READ</c> for the OAuth scope.</summary>
    public Task<SquareResponse<RetrieveBookingCustomAttributeDefinitionResponse>> RetrieveDefinitionAsync(string key, BookingCustomAttributesRetrieveDefinitionOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingCustomAttributesApi.RetrieveDefinition(key, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateBookingCustomAttributeDefinition. Updates a bookings custom attribute definition. To call this endpoint with buyer-level permissions, set <c>APPOINTMENTS_WRITE</c> for the OAuth scope. To call this endpoint with seller-level permissions, set <c>APPOINTMENTS_ALL_WRITE</c> and <c>APPOINTMENTS_WRITE</c> for the OAuth scope. For calls to this endpoint with seller-level permissions to succeed, the seller must have subscribed to *Appointments Plus* or *Appointments Premium*.</summary>
    public Task<SquareResponse<UpdateBookingCustomAttributeDefinitionResponse>> UpdateDefinitionAsync(string key, UpdateBookingCustomAttributeDefinitionRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingCustomAttributesApi.UpdateDefinition(key, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteBookingCustomAttributeDefinition. Deletes a bookings custom attribute definition. To call this endpoint with buyer-level permissions, set <c>APPOINTMENTS_WRITE</c> for the OAuth scope. To call this endpoint with seller-level permissions, set <c>APPOINTMENTS_ALL_WRITE</c> and <c>APPOINTMENTS_WRITE</c> for the OAuth scope. For calls to this endpoint with seller-level permissions to succeed, the seller must have subscribed to *Appointments Plus* or *Appointments Premium*.</summary>
    public Task<SquareResponse<DeleteBookingCustomAttributeDefinitionResponse>> DeleteDefinitionAsync(string key, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingCustomAttributesApi.DeleteDefinition(key, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BulkDeleteBookingCustomAttributes. Bulk deletes bookings custom attributes. To call this endpoint with buyer-level permissions, set <c>APPOINTMENTS_WRITE</c> for the OAuth scope. To call this endpoint with seller-level permissions, set <c>APPOINTMENTS_ALL_WRITE</c> and <c>APPOINTMENTS_WRITE</c> for the OAuth scope. For calls to this endpoint with seller-level permissions to succeed, the seller must have subscribed to *Appointments Plus* or *Appointments Premium*.</summary>
    public Task<SquareResponse<BulkDeleteBookingCustomAttributesResponse>> BulkDeleteAsync(BulkDeleteBookingCustomAttributesRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingCustomAttributesApi.BulkDelete(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BulkUpsertBookingCustomAttributes. Bulk upserts bookings custom attributes. To call this endpoint with buyer-level permissions, set <c>APPOINTMENTS_WRITE</c> for the OAuth scope. To call this endpoint with seller-level permissions, set <c>APPOINTMENTS_ALL_WRITE</c> and <c>APPOINTMENTS_WRITE</c> for the OAuth scope. For calls to this endpoint with seller-level permissions to succeed, the seller must have subscribed to *Appointments Plus* or *Appointments Premium*.</summary>
    public Task<SquareResponse<BulkUpsertBookingCustomAttributesResponse>> BulkUpsertAsync(BulkUpsertBookingCustomAttributesRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingCustomAttributesApi.BulkUpsert(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>ListBookingCustomAttributes. Lists a booking's custom attributes. To call this endpoint with buyer-level permissions, set <c>APPOINTMENTS_READ</c> for the OAuth scope. To call this endpoint with seller-level permissions, set <c>APPOINTMENTS_ALL_READ</c> and <c>APPOINTMENTS_READ</c> for the OAuth scope.</summary>
    public Task<SquareResponse<ListBookingCustomAttributesResponse>> ListAsync(string bookingId, BookingCustomAttributesListOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingCustomAttributesApi.List(bookingId, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveBookingCustomAttribute. Retrieves a bookings custom attribute. To call this endpoint with buyer-level permissions, set <c>APPOINTMENTS_READ</c> for the OAuth scope. To call this endpoint with seller-level permissions, set <c>APPOINTMENTS_ALL_READ</c> and <c>APPOINTMENTS_READ</c> for the OAuth scope.</summary>
    public Task<SquareResponse<RetrieveBookingCustomAttributeResponse>> RetrieveAsync(string bookingId, string key, BookingCustomAttributesRetrieveOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingCustomAttributesApi.Retrieve(bookingId, key, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpsertBookingCustomAttribute. Upserts a bookings custom attribute. To call this endpoint with buyer-level permissions, set <c>APPOINTMENTS_WRITE</c> for the OAuth scope. To call this endpoint with seller-level permissions, set <c>APPOINTMENTS_ALL_WRITE</c> and <c>APPOINTMENTS_WRITE</c> for the OAuth scope. For calls to this endpoint with seller-level permissions to succeed, the seller must have subscribed to *Appointments Plus* or *Appointments Premium*.</summary>
    public Task<SquareResponse<UpsertBookingCustomAttributeResponse>> UpsertAsync(string bookingId, string key, UpsertBookingCustomAttributeRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingCustomAttributesApi.Upsert(bookingId, key, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteBookingCustomAttribute. Deletes a bookings custom attribute. To call this endpoint with buyer-level permissions, set <c>APPOINTMENTS_WRITE</c> for the OAuth scope. To call this endpoint with seller-level permissions, set <c>APPOINTMENTS_ALL_WRITE</c> and <c>APPOINTMENTS_WRITE</c> for the OAuth scope. For calls to this endpoint with seller-level permissions to succeed, the seller must have subscribed to *Appointments Plus* or *Appointments Premium*.</summary>
    public Task<SquareResponse<DeleteBookingCustomAttributeResponse>> DeleteAsync(string bookingId, string key, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingCustomAttributesApi.Delete(bookingId, key, _transport.Headers(requestOptions), cancellationToken));
}
