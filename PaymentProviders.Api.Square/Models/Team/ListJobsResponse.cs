using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a ListJobs response. Either <c>jobs</c> or <c>errors</c> is present in the response. If additional results are available, the <c>cursor</c> field is also present.</summary>
public class ListJobsResponse
{
    /// <summary>The retrieved jobs. A single paged response contains up to 100 jobs.</summary>
    [JsonProperty("jobs")]
    public List<Job>? Jobs { get; set; }

    /// <summary>An opaque cursor used to retrieve the next page of results. This field is present only if the request succeeded and additional results are available. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>The errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
