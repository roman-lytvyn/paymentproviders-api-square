using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Response payload for the BulkRetrieveTeamMemberBookingProfiles endpoint.</summary>
public class BulkRetrieveTeamMemberBookingProfilesResponse
{
    /// <summary>The returned team members' booking profiles, as a map with <c>team_member_id</c> as the key and TeamMemberBookingProfile the value.</summary>
    [JsonProperty("team_member_booking_profiles")]
    public Dictionary<string, RetrieveTeamMemberBookingProfileResponse>? TeamMemberBookingProfiles { get; set; }

    /// <summary>Errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
