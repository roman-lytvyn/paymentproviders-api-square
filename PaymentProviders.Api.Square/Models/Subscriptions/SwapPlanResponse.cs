using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines output parameters in a response of the SwapPlan endpoint.</summary>
public class SwapPlanResponse
{
    /// <summary>Errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The subscription with the updated subscription plan.</summary>
    [JsonProperty("subscription")]
    public Subscription? Subscription { get; set; }

    /// <summary>A list of a <c>SWAP_PLAN</c> action created by the request.</summary>
    [JsonProperty("actions")]
    public List<SubscriptionAction>? Actions { get; set; }
}
