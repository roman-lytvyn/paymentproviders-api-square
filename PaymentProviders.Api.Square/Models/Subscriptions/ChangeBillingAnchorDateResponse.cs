using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines output parameters in a request to the ChangeBillingAnchorDate endpoint.</summary>
public class ChangeBillingAnchorDateResponse
{
    /// <summary>Errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The specified subscription for updating billing anchor date.</summary>
    [JsonProperty("subscription")]
    public Subscription? Subscription { get; set; }

    /// <summary>A list of a single billing anchor date change for the subscription.</summary>
    [JsonProperty("actions")]
    public List<SubscriptionAction>? Actions { get; set; }
}
