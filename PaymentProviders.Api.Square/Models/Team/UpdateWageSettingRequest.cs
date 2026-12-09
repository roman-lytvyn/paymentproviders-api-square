using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an update request for the <c>WageSetting</c> object describing a <c>TeamMember</c>.</summary>
public class UpdateWageSettingRequest
{
    /// <summary>The complete <c>WageSetting</c> object. For all job assignments, specify one of the following: - <c>job_id</c> (recommended) - If needed, call ListJobs to get a list of all jobs. Requires Square API version 2024-12-18 or later. - <c>job_title</c> - Use the exact, case-sensitive spelling of an existing title unless you want to create a new job. This value is ignored if <c>job_id</c> is also provided.</summary>
    [JsonProperty("wage_setting")]
    public WageSetting? WageSetting { get; set; }
}
