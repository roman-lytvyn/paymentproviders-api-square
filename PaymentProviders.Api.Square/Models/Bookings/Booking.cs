using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a booking as a time-bound service contract for a seller's staff member to provide a specified service at a given location to a requesting customer in one or more appointment segments.</summary>
public class Booking
{
    /// <summary>A unique ID of this object representing a booking.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The revision number for the booking used for optimistic concurrency.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }

    /// <summary>The status of the booking, describing where the booking stands with respect to the booking state machine. See BookingStatus for possible values</summary>
    /// <seealso cref="BookingStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The RFC 3339 timestamp specifying the creation time of this booking.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The RFC 3339 timestamp specifying the most recent update time of this booking.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The RFC 3339 timestamp specifying the starting time of this booking.</summary>
    [JsonProperty("start_at")]
    public string? StartAt { get; set; }

    /// <summary>The ID of the Location object representing the location where the booked service is provided. Once set when the booking is created, its value cannot be changed.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>The ID of the Customer object representing the customer receiving the booked service.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>The free-text field for the customer to supply notes about the booking. For example, the note can be preferences that cannot be expressed by supported attributes of a relevant CatalogObject instance.</summary>
    [JsonProperty("customer_note")]
    public string? CustomerNote { get; set; }

    /// <summary>The free-text field for the seller to supply notes about the booking. For example, the note can be preferences that cannot be expressed by supported attributes of a specific CatalogObject instance. This field should not be visible to customers.</summary>
    [JsonProperty("seller_note")]
    public string? SellerNote { get; set; }

    /// <summary>A list of appointment segments for this booking.</summary>
    [JsonProperty("appointment_segments")]
    public List<AppointmentSegment>? AppointmentSegments { get; set; }

    /// <summary>Additional time at the end of a booking. Applications should not make this field visible to customers of a seller.</summary>
    [JsonProperty("transition_time_minutes")]
    public long? TransitionTimeMinutes { get; set; }

    /// <summary>Whether the booking is of a full business day.</summary>
    [JsonProperty("all_day")]
    public bool? AllDay { get; set; }

    /// <summary>The type of location where the booking is held. See BusinessAppointmentSettingsBookingLocationType for possible values</summary>
    /// <seealso cref="BusinessAppointmentSettingsBookingLocationType"/>
    [JsonProperty("location_type")]
    public string? LocationType { get; set; }

    /// <summary>Information about the booking creator.</summary>
    [JsonProperty("creator_details")]
    public BookingCreatorDetails? CreatorDetails { get; set; }

    /// <summary>The source of the booking. Access to this field requires seller-level permissions. See BookingBookingSource for possible values</summary>
    /// <seealso cref="BookingBookingSource"/>
    [JsonProperty("source")]
    public string? Source { get; set; }

    /// <summary>Stores a customer address if the location type is <c>CUSTOMER_LOCATION</c>.</summary>
    [JsonProperty("address")]
    public Address? Address { get; set; }
}
