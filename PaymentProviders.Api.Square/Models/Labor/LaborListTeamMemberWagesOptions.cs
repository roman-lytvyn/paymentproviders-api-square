using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>Labor.ListTeamMemberWagesAsync</c>.</summary>
public class LaborListTeamMemberWagesOptions
{
    /// <summary>Filter the returned wages to only those that are associated with the specified team member.</summary>
    public string? TeamMemberId { get; set; }

    /// <summary>The maximum number of <c>TeamMemberWage</c> results to return per page. The number can range between 1 and 200. The default is 200.</summary>
    public long? Limit { get; set; }

    /// <summary>A pointer to the next page of <c>EmployeeWage</c> results to fetch.</summary>
    public string? Cursor { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("team_member_id", TeamMemberId)
            .Add("limit", Limit)
            .Add("cursor", Cursor)
            .Values;
}
