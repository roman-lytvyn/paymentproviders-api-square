using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CheckoutLocationSettingsPolicy
{
    /// <summary>A unique ID to identify the policy when making changes. You must set the UID for policy updates, but it’s optional when setting new policies.</summary>
    [JsonProperty("uid")]
    public string? Uid { get; set; }

    /// <summary>The title of the policy. This is required when setting the description, though you can update it in a different request.</summary>
    [JsonProperty("title")]
    public string? Title { get; set; }

    /// <summary>The description of the policy.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }
}
