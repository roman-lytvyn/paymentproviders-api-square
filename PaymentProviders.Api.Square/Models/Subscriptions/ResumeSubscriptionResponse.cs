using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines output parameters in a response from the ResumeSubscription endpoint.</summary>
public class ResumeSubscriptionResponse
{
    /// <summary>Errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The resumed subscription.</summary>
    [JsonProperty("subscription")]
    public Subscription? Subscription { get; set; }

    /// <summary>A list of <c>RESUME</c> actions created by the request and scheduled for the subscription.</summary>
    [JsonProperty("actions")]
    public List<SubscriptionAction>? Actions { get; set; }
}
