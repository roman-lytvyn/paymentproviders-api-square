using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Request payload for the BulkRetrieveTeamMemberBookingProfiles endpoint.</summary>
public class BulkRetrieveTeamMemberBookingProfilesRequest
{
    /// <summary>A non-empty list of IDs of team members whose booking profiles you want to retrieve.</summary>
    [JsonProperty("team_member_ids")]
    public List<string>? TeamMemberIds { get; set; }
}
