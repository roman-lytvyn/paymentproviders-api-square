using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class ConfirmationOptions
{
    /// <summary>The title text to display in the confirmation screen flow on the Terminal.</summary>
    [JsonProperty("title")]
    public string? Title { get; set; }

    /// <summary>The agreement details to display in the confirmation flow on the Terminal.</summary>
    [JsonProperty("body")]
    public string? Body { get; set; }

    /// <summary>The button text to display indicating the customer agrees to the displayed terms.</summary>
    [JsonProperty("agree_button_text")]
    public string? AgreeButtonText { get; set; }

    /// <summary>The button text to display indicating the customer does not agree to the displayed terms.</summary>
    [JsonProperty("disagree_button_text")]
    public string? DisagreeButtonText { get; set; }

    /// <summary>The result of the buyer’s actions when presented with the confirmation screen.</summary>
    [JsonProperty("decision")]
    public ConfirmationDecision? Decision { get; set; }
}
