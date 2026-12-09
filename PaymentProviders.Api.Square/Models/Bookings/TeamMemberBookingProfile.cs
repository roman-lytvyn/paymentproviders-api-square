using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The booking profile of a seller's team member, including the team member's ID, display name, description and whether the team member can be booked as a service provider.</summary>
public class TeamMemberBookingProfile
{
    /// <summary>The ID of the TeamMember object for the team member associated with the booking profile.</summary>
    [JsonProperty("team_member_id")]
    public string? TeamMemberId { get; set; }

    /// <summary>The description of the team member.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The display name of the team member.</summary>
    [JsonProperty("display_name")]
    public string? DisplayName { get; set; }

    /// <summary>Indicates whether the team member can be booked through the Bookings API or the seller's online booking channel or site (<c>true</c>) or not (<c>false</c>).</summary>
    [JsonProperty("is_bookable")]
    public bool? IsBookable { get; set; }

    /// <summary>The URL of the team member's image for the bookings profile.</summary>
    [JsonProperty("profile_image_url")]
    public string? ProfileImageUrl { get; set; }
}
