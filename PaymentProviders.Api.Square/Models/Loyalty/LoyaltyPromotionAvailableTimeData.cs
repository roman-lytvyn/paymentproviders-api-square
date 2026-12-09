using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents scheduling information that determines when purchases can qualify to earn points from a loyalty promotion.</summary>
public class LoyaltyPromotionAvailableTimeData
{
    /// <summary>The date that the promotion starts, in <c>YYYY-MM-DD</c> format. Square populates this field based on the provided <c>time_periods</c>.</summary>
    [JsonProperty("start_date")]
    public string? StartDate { get; set; }

    /// <summary>The date that the promotion ends, in <c>YYYY-MM-DD</c> format. Square populates this field based on the provided <c>time_periods</c>. If an end date is not specified, an <c>ACTIVE</c> promotion remains available until it is canceled.</summary>
    [JsonProperty("end_date")]
    public string? EndDate { get; set; }

    /// <summary>A list of iCalendar (RFC 5545) events (<c>VEVENT</c>). Each event represents an available time period per day or days of the week. A day can have a maximum of one available time period. Only <c>DTSTART</c>, <c>DURATION</c>, and <c>RRULE</c> are supported. <c>DTSTART</c> and <c>DURATION</c> are required and timestamps must be in local (unzoned) time format. Include <c>RRULE</c> to specify recurring promotions, an end date (using the <c>UNTIL</c> keyword), or both. For more information, see Available time. Note that <c>BEGIN:VEVENT</c> and <c>END:VEVENT</c> are optional in a <c>CreateLoyaltyPromotion</c> request but are always included in the response.</summary>
    [JsonProperty("time_periods")]
    public List<string>? TimePeriods { get; set; }
}
