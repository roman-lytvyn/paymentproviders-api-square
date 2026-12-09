using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines input parameters in a request to the ResumeSubscription endpoint.</summary>
public class ResumeSubscriptionRequest
{
    /// <summary>The <c>YYYY-MM-DD</c>-formatted date when the subscription reactivated.</summary>
    [JsonProperty("resume_effective_date")]
    public string? ResumeEffectiveDate { get; set; }

    /// <summary>The timing to resume a subscription, relative to the specified <c>resume_effective_date</c> attribute value. See ChangeTiming for possible values</summary>
    /// <seealso cref="ChangeTiming"/>
    [JsonProperty("resume_change_timing")]
    public string? ResumeChangeTiming { get; set; }
}
