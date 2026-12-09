using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CollectedData
{
    /// <summary>The buyer's input text.</summary>
    [JsonProperty("input_text")]
    public string? InputText { get; set; }
}
