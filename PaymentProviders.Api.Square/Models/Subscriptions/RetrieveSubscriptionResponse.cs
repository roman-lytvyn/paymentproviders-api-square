using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines output parameters in a response from the RetrieveSubscription endpoint.</summary>
public class RetrieveSubscriptionResponse
{
    /// <summary>Errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The subscription retrieved.</summary>
    [JsonProperty("subscription")]
    public Subscription? Subscription { get; set; }
}
