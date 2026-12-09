using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines an appointment segment of a booking.</summary>
public class AppointmentSegment
{
    /// <summary>The time span in minutes of an appointment segment.</summary>
    [JsonProperty("duration_minutes")]
    public long? DurationMinutes { get; set; }

    /// <summary>The ID of the CatalogItemVariation object representing the service booked in this segment.</summary>
    [JsonProperty("service_variation_id")]
    public string? ServiceVariationId { get; set; }

    /// <summary>The ID of the TeamMember object representing the team member booked in this segment.</summary>
    [JsonProperty("team_member_id")]
    public string? TeamMemberId { get; set; }

    /// <summary>The current version of the item variation representing the service booked in this segment.</summary>
    [JsonProperty("service_variation_version")]
    public long? ServiceVariationVersion { get; set; }

    /// <summary>Time between the end of this segment and the beginning of the subsequent segment.</summary>
    [JsonProperty("intermission_minutes")]
    public long? IntermissionMinutes { get; set; }

    /// <summary>Whether the customer accepts any team member, instead of a specific one, to serve this segment.</summary>
    [JsonProperty("any_team_member")]
    public bool? AnyTeamMember { get; set; }

    /// <summary>The IDs of the seller-accessible resources used for this appointment segment.</summary>
    [JsonProperty("resource_ids")]
    public List<string>? ResourceIds { get; set; }
}
