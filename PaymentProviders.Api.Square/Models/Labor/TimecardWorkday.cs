using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A <c>Timecard</c> search query filter parameter that sets a range of days that a <c>Timecard</c> must start or end in before passing the filter condition.</summary>
public class TimecardWorkday
{
    /// <summary>Dates for fetching the timecards.</summary>
    [JsonProperty("date_range")]
    public DateRange? DateRange { get; set; }

    /// <summary>The strategy on which the dates are applied. See TimecardWorkdayMatcher for possible values</summary>
    /// <seealso cref="TimecardWorkdayMatcher"/>
    [JsonProperty("match_timecards_by")]
    public string? MatchTimecardsBy { get; set; }

    /// <summary>Location-specific timezones convert workdays to datetime filters. Every location included in the query must have a timezone or this field must be provided as a fallback. Format: the IANA timezone database identifier for the relevant timezone.</summary>
    [JsonProperty("default_timezone")]
    public string? DefaultTimezone { get; set; }
}
