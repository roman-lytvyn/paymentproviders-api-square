using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the response body of a request to the TestWebhookSubscription endpoint. Note: If there are errors processing the request, the SubscriptionTestResult field is not present.</summary>
public class TestWebhookSubscriptionResponse
{
    /// <summary>Information on errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The SubscriptionTestResult.</summary>
    [JsonProperty("subscription_test_result")]
    public SubscriptionTestResult? SubscriptionTestResult { get; set; }
}
