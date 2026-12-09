using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines output parameters in a response of the DeleteSubscriptionAction endpoint.</summary>
public class DeleteSubscriptionActionResponse
{
    /// <summary>Errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The subscription that has the specified action deleted.</summary>
    [JsonProperty("subscription")]
    public Subscription? Subscription { get; set; }
}
