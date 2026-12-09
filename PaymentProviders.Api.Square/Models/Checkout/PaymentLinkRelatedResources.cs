using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class PaymentLinkRelatedResources
{
    /// <summary>The order associated with the payment link.</summary>
    [JsonProperty("orders")]
    public List<Order>? Orders { get; set; }

    /// <summary>The subscription plan associated with the payment link.</summary>
    [JsonProperty("subscription_plans")]
    public List<CatalogObject>? SubscriptionPlans { get; set; }
}
