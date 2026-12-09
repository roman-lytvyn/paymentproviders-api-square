using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The booking profile of a seller's location, including the location's ID and whether the location is enabled for online booking.</summary>
public class LocationBookingProfile
{
    /// <summary>The ID of the location.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>Url for the online booking site for this location.</summary>
    [JsonProperty("booking_site_url")]
    public string? BookingSiteUrl { get; set; }

    /// <summary>Indicates whether the location is enabled for online booking.</summary>
    [JsonProperty("online_booking_enabled")]
    public bool? OnlineBookingEnabled { get; set; }
}
