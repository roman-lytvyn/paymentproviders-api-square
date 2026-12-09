using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines output parameters in a response from the PauseSubscription endpoint.</summary>
public class PauseSubscriptionResponse
{
    /// <summary>Errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The subscription to be paused by the scheduled <c>PAUSE</c> action.</summary>
    [JsonProperty("subscription")]
    public Subscription? Subscription { get; set; }

    /// <summary>The list of a <c>PAUSE</c> action and a possible <c>RESUME</c> action created by the request.</summary>
    [JsonProperty("actions")]
    public List<SubscriptionAction>? Actions { get; set; }
}
