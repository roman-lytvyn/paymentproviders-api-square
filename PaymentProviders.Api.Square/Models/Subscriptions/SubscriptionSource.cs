using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The origination details of the subscription.</summary>
public class SubscriptionSource
{
    /// <summary>The name used to identify the place (physical or digital) that a subscription originates. If unset, the name defaults to the name of the application that created the subscription.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}
