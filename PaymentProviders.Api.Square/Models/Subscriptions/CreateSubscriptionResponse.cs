using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines output parameters in a response from the CreateSubscription endpoint.</summary>
public class CreateSubscriptionResponse
{
    /// <summary>Errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The newly created subscription. For more information, see Subscription object.</summary>
    [JsonProperty("subscription")]
    public Subscription? Subscription { get; set; }
}
