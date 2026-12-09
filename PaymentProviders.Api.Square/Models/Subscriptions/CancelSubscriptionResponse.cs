using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines output parameters in a response from the CancelSubscription endpoint.</summary>
public class CancelSubscriptionResponse
{
    /// <summary>Errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The specified subscription scheduled for cancellation according to the action created by the request.</summary>
    [JsonProperty("subscription")]
    public Subscription? Subscription { get; set; }

    /// <summary>A list of a single <c>CANCEL</c> action scheduled for the subscription.</summary>
    [JsonProperty("actions")]
    public List<SubscriptionAction>? Actions { get; set; }
}
