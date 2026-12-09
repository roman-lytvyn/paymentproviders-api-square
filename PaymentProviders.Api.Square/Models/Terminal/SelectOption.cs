using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class SelectOption
{
    /// <summary>The reference id for the option.</summary>
    [JsonProperty("reference_id")]
    public string? ReferenceId { get; set; }

    /// <summary>The title text that displays in the select option button.</summary>
    [JsonProperty("title")]
    public string? Title { get; set; }
}
