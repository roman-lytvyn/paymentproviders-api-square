using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines input parameters in a request to the UpdateSubscription endpoint.</summary>
public class UpdateSubscriptionRequest
{
    /// <summary>The subscription object containing the current version, and fields to update. Unset fields will be left at their current server values, and JSON <c>null</c> values will be treated as a request to clear the relevant data.</summary>
    [JsonProperty("subscription")]
    public Subscription? Subscription { get; set; }
}
