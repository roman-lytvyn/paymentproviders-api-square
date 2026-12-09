using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a time period - either a single period or a repeating period.</summary>
public class CatalogTimePeriod
{
    /// <summary>An iCalendar (RFC 5545) event, which specifies the name, timing, duration and recurrence of this time period. Example: Only <c>SUMMARY</c>, <c>DTSTART</c>, <c>DURATION</c> and <c>RRULE</c> fields are supported. <c>DTSTART</c> must be in local (unzoned) time format. Note that while <c>BEGIN:VEVENT</c> and <c>END:VEVENT</c> is not required in the request. The response will always include them.</summary>
    [JsonProperty("event")]
    public string? Event { get; set; }
}
