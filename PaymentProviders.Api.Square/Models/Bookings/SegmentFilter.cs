using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A query filter to search for buyer-accessible appointment segments by.</summary>
public class SegmentFilter
{
    /// <summary>The ID of the CatalogItemVariation object representing the service booked in this segment.</summary>
    [JsonProperty("service_variation_id")]
    public string? ServiceVariationId { get; set; }

    /// <summary>A query filter to search for buyer-accessible appointment segments with service-providing team members matching the specified list of team member IDs. Supported query expressions are - <c>ANY</c>: return the appointment segments with team members whose IDs match any member in this list. - <c>NONE</c>: return the appointment segments with team members whose IDs are not in this list. - <c>ALL</c>: not supported. When no expression is specified, any service-providing team member is eligible to fulfill the Booking.</summary>
    [JsonProperty("team_member_id_filter")]
    public FilterValue? TeamMemberIdFilter { get; set; }
}
