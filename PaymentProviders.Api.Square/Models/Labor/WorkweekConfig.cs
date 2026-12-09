using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Sets the day of the week and hour of the day that a business starts a workweek. This is used to calculate overtime pay.</summary>
public class WorkweekConfig
{
    /// <summary>The UUID for this object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The day of the week on which a business week starts for compensation purposes. See Weekday for possible values</summary>
    /// <seealso cref="Weekday"/>
    [JsonProperty("start_of_week")]
    public string? StartOfWeek { get; set; }

    /// <summary>The local time at which a business week starts. Represented as a string in <c>HH:MM</c> format (<c>HH:MM:SS</c> is also accepted, but seconds are truncated).</summary>
    [JsonProperty("start_of_day_local_time")]
    public string? StartOfDayLocalTime { get; set; }

    /// <summary>Used for resolving concurrency issues. The request fails if the version provided does not match the server version at the time of the request. If not provided, Square executes a blind write; potentially overwriting data from another write.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }

    /// <summary>A read-only timestamp in RFC 3339 format; presented in UTC.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>A read-only timestamp in RFC 3339 format; presented in UTC.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
