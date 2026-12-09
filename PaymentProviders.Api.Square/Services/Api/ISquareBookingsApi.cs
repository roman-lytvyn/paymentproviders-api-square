using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareBookingsApi
{
    [Get("/v2/bookings")]
    Task<ApiResponse<ListBookingsResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/bookings")]
    Task<ApiResponse<CreateBookingResponse>> Create([Body] CreateBookingRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/bookings/availability/search")]
    Task<ApiResponse<SearchAvailabilityResponse>> SearchAvailability([Body] SearchAvailabilityRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/bookings/bulk-retrieve")]
    Task<ApiResponse<BulkRetrieveBookingsResponse>> BulkRetrieve([Body] BulkRetrieveBookingsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/bookings/business-booking-profile")]
    Task<ApiResponse<RetrieveBusinessBookingProfileResponse>> RetrieveBusinessProfile([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/bookings/location-booking-profiles")]
    Task<ApiResponse<ListLocationBookingProfilesResponse>> ListLocationProfiles([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/bookings/location-booking-profiles/{locationId}")]
    Task<ApiResponse<RetrieveLocationBookingProfileResponse>> RetrieveLocationProfile(string locationId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/bookings/team-member-booking-profiles")]
    Task<ApiResponse<ListTeamMemberBookingProfilesResponse>> ListTeamMemberProfiles([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/bookings/team-member-booking-profiles/bulk-retrieve")]
    Task<ApiResponse<BulkRetrieveTeamMemberBookingProfilesResponse>> BulkRetrieveTeamMemberProfiles([Body] BulkRetrieveTeamMemberBookingProfilesRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/bookings/team-member-booking-profiles/{teamMemberId}")]
    Task<ApiResponse<RetrieveTeamMemberBookingProfileResponse>> RetrieveTeamMemberProfile(string teamMemberId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/bookings/{bookingId}")]
    Task<ApiResponse<RetrieveBookingResponse>> Retrieve(string bookingId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/bookings/{bookingId}")]
    Task<ApiResponse<UpdateBookingResponse>> Update(string bookingId, [Body] UpdateBookingRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/bookings/{bookingId}/cancel")]
    Task<ApiResponse<CancelBookingResponse>> Cancel(string bookingId, [Body] CancelBookingRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
