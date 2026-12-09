using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a response from a retrieve request containing a <c>TeamMember</c> object or error messages.</summary>
public class RetrieveTeamMemberResponse
{
    /// <summary>The successfully retrieved <c>TeamMember</c> object.</summary>
    [JsonProperty("team_member")]
    public TeamMember? TeamMember { get; set; }

    /// <summary>The errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
