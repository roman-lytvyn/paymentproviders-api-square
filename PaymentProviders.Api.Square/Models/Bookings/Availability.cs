using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines an appointment slot that encapsulates the appointment segments, location and starting time available for booking.</summary>
public class Availability
{
    /// <summary>The RFC 3339 timestamp specifying the beginning time of the slot available for booking.</summary>
    [JsonProperty("start_at")]
    public string? StartAt { get; set; }

    /// <summary>The ID of the location available for booking.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>The list of appointment segments available for booking</summary>
    [JsonProperty("appointment_segments")]
    public List<AppointmentSegment>? AppointmentSegments { get; set; }
}
