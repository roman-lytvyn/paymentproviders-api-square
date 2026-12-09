using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines output parameters in a response of the BulkSwapPlan endpoint.</summary>
public class BulkSwapPlanResponse
{
    /// <summary>Errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The number of affected subscriptions.</summary>
    [JsonProperty("affected_subscriptions")]
    public long? AffectedSubscriptions { get; set; }
}
