using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A response to a request to get a <c>TeamMemberWage</c>. The response contains the requested <c>TeamMemberWage</c> objects and might contain a set of <c>Error</c> objects if the request resulted in errors.</summary>
public class GetTeamMemberWageResponse
{
    /// <summary>The requested <c>TeamMemberWage</c> object.</summary>
    [JsonProperty("team_member_wage")]
    public TeamMemberWage? TeamMemberWage { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
