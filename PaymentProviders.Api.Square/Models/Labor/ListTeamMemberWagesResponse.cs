using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The response to a request for a set of <c>TeamMemberWage</c> objects. The response contains a set of <c>TeamMemberWage</c> objects.</summary>
public class ListTeamMemberWagesResponse
{
    /// <summary>A page of <c>TeamMemberWage</c> results.</summary>
    [JsonProperty("team_member_wages")]
    public List<TeamMemberWage>? TeamMemberWages { get; set; }

    /// <summary>The value supplied in the subsequent request to fetch the next page of <c>TeamMemberWage</c> results.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
