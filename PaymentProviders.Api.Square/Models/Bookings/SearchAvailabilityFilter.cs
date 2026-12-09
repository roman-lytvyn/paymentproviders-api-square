using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A query filter to search for buyer-accessible availabilities by.</summary>
public class SearchAvailabilityFilter
{
    /// <summary>The query expression to search for buy-accessible availabilities with their starting times falling within the specified time range. The time range must be at least 24 hours and at most 32 days long. For waitlist availabilities, the time range can be 0 or more up to 367 days long.</summary>
    [JsonProperty("start_at_range")]
    public TimeRange? StartAtRange { get; set; }

    /// <summary>The query expression to search for buyer-accessible availabilities with their location IDs matching the specified location ID. This query expression cannot be set if <c>booking_id</c> is set.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>The query expression to search for buyer-accessible availabilities matching the specified list of segment filters. If the size of the <c>segment_filters</c> list is <c>n</c>, the search returns availabilities with <c>n</c> segments per availability. This query expression cannot be set if <c>booking_id</c> is set.</summary>
    [JsonProperty("segment_filters")]
    public List<SegmentFilter>? SegmentFilters { get; set; }

    /// <summary>The query expression to search for buyer-accessible availabilities for an existing booking by matching the specified <c>booking_id</c> value. This is commonly used to reschedule an appointment. If this expression is set, the <c>location_id</c> and <c>segment_filters</c> expressions cannot be set.</summary>
    [JsonProperty("booking_id")]
    public string? BookingId { get; set; }
}
