using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines a filter used in a search for <c>Timecard</c> records. <c>AND</c> logic is used by Square's servers to apply each filter property specified.</summary>
public class TimecardFilter
{
    /// <summary>Fetch timecards for the specified location.</summary>
    [JsonProperty("location_ids")]
    public List<string>? LocationIds { get; set; }

    /// <summary>Fetch a <c>Timecard</c> instance by <c>Timecard.status</c>. See TimecardFilterStatus for possible values</summary>
    /// <seealso cref="TimecardFilterStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Fetch <c>Timecard</c> instances that start in the time range - Inclusive.</summary>
    [JsonProperty("start")]
    public TimeRange? Start { get; set; }

    /// <summary>Fetch the <c>Timecard</c> instances that end in the time range - Inclusive.</summary>
    [JsonProperty("end")]
    public TimeRange? End { get; set; }

    /// <summary>Fetch the <c>Timecard</c> instances based on the workday date range.</summary>
    [JsonProperty("workday")]
    public TimecardWorkday? Workday { get; set; }

    /// <summary>Fetch timecards for the specified team members.</summary>
    [JsonProperty("team_member_ids")]
    public List<string>? TeamMemberIds { get; set; }
}
