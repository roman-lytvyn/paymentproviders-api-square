using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a job that can be assigned to team members. This object defines the job's title and tip eligibility. Compensation is defined in a job assignment in a team member's wage setting.</summary>
public class Job
{
    /// <summary>Read only The unique Square-assigned ID of the job. If you need a job ID for an API request, call ListJobs or use the ID returned when you created the job. You can also get job IDs from a team member's wage setting.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The title of the job.</summary>
    [JsonProperty("title")]
    public string? Title { get; set; }

    /// <summary>Indicates whether team members can earn tips for the job.</summary>
    [JsonProperty("is_tip_eligible")]
    public bool? IsTipEligible { get; set; }

    /// <summary>The timestamp when the job was created, in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The timestamp when the job was last updated, in RFC 3339 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>Read only The current version of the job. Include this field in <c>UpdateJob</c> requests to enable optimistic concurrency control and avoid overwrites from concurrent requests. Requests fail if the provided version doesn't match the server version at the time of the request.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }
}
