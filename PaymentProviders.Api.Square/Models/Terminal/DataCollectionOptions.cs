using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class DataCollectionOptions
{
    /// <summary>The title text to display in the data collection flow on the Terminal.</summary>
    [JsonProperty("title")]
    public string? Title { get; set; }

    /// <summary>The body text to display under the title in the data collection screen flow on the Terminal.</summary>
    [JsonProperty("body")]
    public string? Body { get; set; }

    /// <summary>Represents the type of the input text. See InputType for possible values</summary>
    /// <seealso cref="DataCollectionOptionsInputType"/>
    [JsonProperty("input_type")]
    public string? InputType { get; set; }

    /// <summary>The buyer’s input text from the data collection screen.</summary>
    [JsonProperty("collected_data")]
    public CollectedData? CollectedData { get; set; }
}
