using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a generic time range. The start and end values are represented in RFC 3339 format. Time ranges are customized to be inclusive or exclusive based on the needs of a particular endpoint. Refer to the relevant endpoint-specific documentation to determine how time ranges are handled.</summary>
public class TimeRange
{
    /// <summary>A datetime value in RFC 3339 format indicating when the time range starts.</summary>
    [JsonProperty("start_at")]
    public string? StartAt { get; set; }

    /// <summary>A datetime value in RFC 3339 format indicating when the time range ends.</summary>
    [JsonProperty("end_at")]
    public string? EndAt { get; set; }
}
