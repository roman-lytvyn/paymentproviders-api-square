using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class ListTeamMemberBookingProfilesResponse
{
    /// <summary>The list of team member booking profiles. The results are returned in the ascending order of the time when the team member booking profiles were last updated. Multiple booking profiles updated at the same time are further sorted in the ascending order of their IDs.</summary>
    [JsonProperty("team_member_booking_profiles")]
    public List<TeamMemberBookingProfile>? TeamMemberBookingProfiles { get; set; }

    /// <summary>The pagination cursor to be used in the subsequent request to get the next page of the results. Stop retrieving the next page of the results when the cursor is not set.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
