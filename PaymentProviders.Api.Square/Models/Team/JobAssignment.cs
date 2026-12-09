using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a job assigned to a team member, including the compensation the team member earns for the job. Job assignments are listed in the team member's wage setting.</summary>
public class JobAssignment
{
    /// <summary>The title of the job.</summary>
    [JsonProperty("job_title")]
    public string? JobTitle { get; set; }

    /// <summary>The current pay type for the job assignment used to calculate the pay amount in a pay period. See JobAssignmentPayType for possible values</summary>
    /// <seealso cref="JobAssignmentPayType"/>
    [JsonProperty("pay_type")]
    public string? PayType { get; set; }

    /// <summary>The hourly pay rate of the job. For <c>SALARY</c> pay types, Square calculates the hourly rate based on <c>annual_rate</c> and <c>weekly_hours</c>.</summary>
    [JsonProperty("hourly_rate")]
    public Money? HourlyRate { get; set; }

    /// <summary>The total pay amount for a 12-month period on the job. Set if the job <c>PayType</c> is <c>SALARY</c>.</summary>
    [JsonProperty("annual_rate")]
    public Money? AnnualRate { get; set; }

    /// <summary>The planned hours per week for the job. Set if the job <c>PayType</c> is <c>SALARY</c>.</summary>
    [JsonProperty("weekly_hours")]
    public long? WeeklyHours { get; set; }

    /// <summary>The ID of the job.</summary>
    [JsonProperty("job_id")]
    public string? JobId { get; set; }
}
