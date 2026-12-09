using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents information about the application used to generate a change.</summary>
public class SourceApplication
{
    /// <summary>__Read only__ The product type of the application. See Product for possible values</summary>
    /// <seealso cref="Product"/>
    [JsonProperty("product")]
    public string? Product { get; set; }

    /// <summary>__Read only__ The Square-assigned ID of the application. This field is used only if the product type is <c>EXTERNAL_API</c>.</summary>
    [JsonProperty("application_id")]
    public string? ApplicationId { get; set; }

    /// <summary>__Read only__ The display name of the application (for example, <c>"Custom Application"</c> or <c>"Square POS 4.74 for Android"</c>).</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}
