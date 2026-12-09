using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a period of time during which a business location is open.</summary>
public class BusinessHoursPeriod
{
    /// <summary>The day of the week for this time period. See DayOfWeek for possible values</summary>
    /// <seealso cref="DayOfWeek"/>
    [JsonProperty("day_of_week")]
    public string? DayOfWeek { get; set; }

    /// <summary>The start time of a business hours period, specified in local time using partial-time RFC 3339 format. For example, <c>8:30:00</c> for a period starting at 8:30 in the morning. Note that the seconds value is always :00, but it is appended for conformance to the RFC.</summary>
    [JsonProperty("start_local_time")]
    public string? StartLocalTime { get; set; }

    /// <summary>The end time of a business hours period, specified in local time using partial-time RFC 3339 format. For example, <c>21:00:00</c> for a period ending at 9:00 in the evening. Note that the seconds value is always :00, but it is appended for conformance to the RFC.</summary>
    [JsonProperty("end_local_time")]
    public string? EndLocalTime { get; set; }
}
