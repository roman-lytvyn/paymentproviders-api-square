using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes a custom form field to add to the checkout page to collect more information from buyers during checkout. For more information, see Specify checkout options.</summary>
public class CustomField
{
    /// <summary>The title of the custom field.</summary>
    [JsonProperty("title")]
    public string? Title { get; set; }
}
