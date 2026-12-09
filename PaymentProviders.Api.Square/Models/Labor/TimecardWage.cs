using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The hourly wage rate used to compensate a team member for a timecard.</summary>
public class TimecardWage
{
    /// <summary>The name of the job performed during this timecard.</summary>
    [JsonProperty("title")]
    public string? Title { get; set; }

    /// <summary>Can be a custom-set hourly wage or the calculated effective hourly wage based on the annual wage and hours worked per week.</summary>
    [JsonProperty("hourly_rate")]
    public Money? HourlyRate { get; set; }

    /// <summary>The ID of the job performed for this timecard. Square labor-reporting UIs might group timecards together by ID.</summary>
    [JsonProperty("job_id")]
    public string? JobId { get; set; }

    /// <summary>Whether team members are eligible for tips when working this job.</summary>
    [JsonProperty("tip_eligible")]
    public bool? TipEligible { get; set; }
}
