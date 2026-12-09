using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a response from a create request containing the created <c>TeamMember</c> object or error messages.</summary>
public class CreateTeamMemberResponse
{
    /// <summary>The successfully created <c>TeamMember</c> object.</summary>
    [JsonProperty("team_member")]
    public TeamMember? TeamMember { get; set; }

    /// <summary>The errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
