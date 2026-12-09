using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines input parameters in a request to the PauseSubscription endpoint.</summary>
public class PauseSubscriptionRequest
{
    /// <summary>The <c>YYYY-MM-DD</c>-formatted date when the scheduled <c>PAUSE</c> action takes place on the subscription. When this date is unspecified or falls within the current billing cycle, the subscription is paused on the starting date of the next billing cycle.</summary>
    [JsonProperty("pause_effective_date")]
    public string? PauseEffectiveDate { get; set; }

    /// <summary>The number of billing cycles the subscription will be paused before it is reactivated. When this is set, a <c>RESUME</c> action is also scheduled to take place on the subscription at the end of the specified pause cycle duration. In this case, neither <c>resume_effective_date</c> nor <c>resume_change_timing</c> may be specified.</summary>
    [JsonProperty("pause_cycle_duration")]
    public long? PauseCycleDuration { get; set; }

    /// <summary>The date when the subscription is reactivated by a scheduled <c>RESUME</c> action. This date must be at least one billing cycle ahead of <c>pause_effective_date</c>.</summary>
    [JsonProperty("resume_effective_date")]
    public string? ResumeEffectiveDate { get; set; }

    /// <summary>The timing whether the subscription is reactivated immediately or at the end of the billing cycle, relative to <c>resume_effective_date</c>. See ChangeTiming for possible values</summary>
    /// <seealso cref="ChangeTiming"/>
    [JsonProperty("resume_change_timing")]
    public string? ResumeChangeTiming { get; set; }

    /// <summary>The user-provided reason to pause the subscription.</summary>
    [JsonProperty("pause_reason")]
    public string? PauseReason { get; set; }
}
