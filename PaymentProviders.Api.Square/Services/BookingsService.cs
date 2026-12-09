using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class BookingsService
{
    private readonly SquareTransport _transport;

    internal BookingsService(SquareTransport transport) => _transport = transport;

    /// <summary>ListBookings. Retrieve a collection of bookings. To call this endpoint with buyer-level permissions, set <c>APPOINTMENTS_READ</c> for the OAuth scope. To call this endpoint with seller-level permissions, set <c>APPOINTMENTS_ALL_READ</c> and <c>APPOINTMENTS_READ</c> for the OAuth scope.</summary>
    public Task<SquareResponse<ListBookingsResponse>> ListAsync(BookingsListOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingsApi.List(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateBooking. Creates a booking. The required input must include the following: - <c>Booking.location_id</c> - <c>Booking.start_at</c> - <c>Booking.AppointmentSegment.team_member_id</c> - <c>Booking.AppointmentSegment.service_variation_id</c> - <c>Booking.AppointmentSegment.service_variation_version</c> To call this endpoint with buyer-level permissions, set <c>APPOINTMENTS_WRITE</c> for the OAuth scope. To call this endpoint with seller-level permissions, set <c>APPOINTMENTS_ALL_WRITE</c> and <c>APPOINTMENTS_WRITE</c> for the OAuth scope. For calls to this endpoint with seller-level permissions to succeed, the seller must have subscribed to *Appointments Plus* or *Appointments Premium*.</summary>
    public Task<SquareResponse<CreateBookingResponse>> CreateAsync(CreateBookingRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>SearchAvailability. Searches for availabilities for booking. To call this endpoint with buyer-level permissions, set <c>APPOINTMENTS_READ</c> for the OAuth scope. To call this endpoint with seller-level permissions, set <c>APPOINTMENTS_ALL_READ</c> and <c>APPOINTMENTS_READ</c> for the OAuth scope.</summary>
    public Task<SquareResponse<SearchAvailabilityResponse>> SearchAvailabilityAsync(SearchAvailabilityRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingsApi.SearchAvailability(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BulkRetrieveBookings. Bulk-Retrieves a list of bookings by booking IDs. To call this endpoint with buyer-level permissions, set <c>APPOINTMENTS_READ</c> for the OAuth scope. To call this endpoint with seller-level permissions, set <c>APPOINTMENTS_ALL_READ</c> and <c>APPOINTMENTS_READ</c> for the OAuth scope.</summary>
    public Task<SquareResponse<BulkRetrieveBookingsResponse>> BulkRetrieveAsync(BulkRetrieveBookingsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingsApi.BulkRetrieve(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveBusinessBookingProfile. Retrieves a seller's booking profile.</summary>
    public Task<SquareResponse<RetrieveBusinessBookingProfileResponse>> RetrieveBusinessProfileAsync(SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingsApi.RetrieveBusinessProfile(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>ListLocationBookingProfiles. Lists location booking profiles of a seller.</summary>
    public Task<SquareResponse<ListLocationBookingProfilesResponse>> ListLocationProfilesAsync(BookingsListLocationProfilesOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingsApi.ListLocationProfiles(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveLocationBookingProfile. Retrieves a seller's location booking profile.</summary>
    public Task<SquareResponse<RetrieveLocationBookingProfileResponse>> RetrieveLocationProfileAsync(string locationId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingsApi.RetrieveLocationProfile(locationId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>ListTeamMemberBookingProfiles. Lists booking profiles for team members.</summary>
    public Task<SquareResponse<ListTeamMemberBookingProfilesResponse>> ListTeamMemberProfilesAsync(BookingsListTeamMemberProfilesOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingsApi.ListTeamMemberProfiles(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BulkRetrieveTeamMemberBookingProfiles. Retrieves one or more team members' booking profiles.</summary>
    public Task<SquareResponse<BulkRetrieveTeamMemberBookingProfilesResponse>> BulkRetrieveTeamMemberProfilesAsync(BulkRetrieveTeamMemberBookingProfilesRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingsApi.BulkRetrieveTeamMemberProfiles(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveTeamMemberBookingProfile. Retrieves a team member's booking profile.</summary>
    public Task<SquareResponse<RetrieveTeamMemberBookingProfileResponse>> RetrieveTeamMemberProfileAsync(string teamMemberId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingsApi.RetrieveTeamMemberProfile(teamMemberId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveBooking. Retrieves a booking. To call this endpoint with buyer-level permissions, set <c>APPOINTMENTS_READ</c> for the OAuth scope. To call this endpoint with seller-level permissions, set <c>APPOINTMENTS_ALL_READ</c> and <c>APPOINTMENTS_READ</c> for the OAuth scope.</summary>
    public Task<SquareResponse<RetrieveBookingResponse>> RetrieveAsync(string bookingId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingsApi.Retrieve(bookingId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateBooking. Updates a booking. To call this endpoint with buyer-level permissions, set <c>APPOINTMENTS_WRITE</c> for the OAuth scope. To call this endpoint with seller-level permissions, set <c>APPOINTMENTS_ALL_WRITE</c> and <c>APPOINTMENTS_WRITE</c> for the OAuth scope. For calls to this endpoint with seller-level permissions to succeed, the seller must have subscribed to *Appointments Plus* or *Appointments Premium*.</summary>
    public Task<SquareResponse<UpdateBookingResponse>> UpdateAsync(string bookingId, UpdateBookingRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingsApi.Update(bookingId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CancelBooking. Cancels an existing booking. To call this endpoint with buyer-level permissions, set <c>APPOINTMENTS_WRITE</c> for the OAuth scope. To call this endpoint with seller-level permissions, set <c>APPOINTMENTS_ALL_WRITE</c> and <c>APPOINTMENTS_WRITE</c> for the OAuth scope. For calls to this endpoint with seller-level permissions to succeed, the seller must have subscribed to *Appointments Plus* or *Appointments Premium*.</summary>
    public Task<SquareResponse<CancelBookingResponse>> CancelAsync(string bookingId, CancelBookingRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BookingsApi.Cancel(bookingId, request, _transport.Headers(requestOptions), cancellationToken));
}
