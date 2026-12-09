using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class RetrieveTeamMemberBookingProfileResponse
{
    /// <summary>The returned team member booking profile.</summary>
    [JsonProperty("team_member_booking_profile")]
    public TeamMemberBookingProfile? TeamMemberBookingProfile { get; set; }

    /// <summary>Errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
