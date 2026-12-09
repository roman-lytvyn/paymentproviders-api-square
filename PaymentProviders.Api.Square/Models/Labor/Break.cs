using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A record of a team member's break on a timecard.</summary>
public class Break
{
    /// <summary>The UUID for this object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>RFC 3339; follows the same timezone information as the timecard. Precision up to the minute is respected; seconds are truncated.</summary>
    [JsonProperty("start_at")]
    public string? StartAt { get; set; }

    /// <summary>RFC 3339; follows the same timezone information as the timecard. Precision up to the minute is respected; seconds are truncated.</summary>
    [JsonProperty("end_at")]
    public string? EndAt { get; set; }

    /// <summary>The BreakType that this break was templated on.</summary>
    [JsonProperty("break_type_id")]
    public string? BreakTypeId { get; set; }

    /// <summary>A human-readable name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Format: RFC-3339 P[n]Y[n]M[n]DT[n]H[n]M[n]S. The expected length of the break. Example for break expected duration of 15 minutes: PT15M</summary>
    [JsonProperty("expected_duration")]
    public string? ExpectedDuration { get; set; }

    /// <summary>Whether this break counts towards time worked for compensation purposes.</summary>
    [JsonProperty("is_paid")]
    public bool? IsPaid { get; set; }
}
