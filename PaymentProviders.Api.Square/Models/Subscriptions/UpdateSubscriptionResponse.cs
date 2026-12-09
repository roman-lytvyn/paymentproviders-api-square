using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines output parameters in a response from the UpdateSubscription endpoint.</summary>
public class UpdateSubscriptionResponse
{
    /// <summary>Errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The updated subscription.</summary>
    [JsonProperty("subscription")]
    public Subscription? Subscription { get; set; }
}
