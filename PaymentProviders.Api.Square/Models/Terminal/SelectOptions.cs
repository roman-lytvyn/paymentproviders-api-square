using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class SelectOptions
{
    /// <summary>The title text to display in the select flow on the Terminal.</summary>
    [JsonProperty("title")]
    public string? Title { get; set; }

    /// <summary>The body text to display in the select flow on the Terminal.</summary>
    [JsonProperty("body")]
    public string? Body { get; set; }

    /// <summary>Represents the buttons/options that should be displayed in the select flow on the Terminal.</summary>
    [JsonProperty("options")]
    public List<SelectOption>? Options { get; set; }

    /// <summary>The buyer’s selected option.</summary>
    [JsonProperty("selected_option")]
    public SelectOption? SelectedOption { get; set; }
}
