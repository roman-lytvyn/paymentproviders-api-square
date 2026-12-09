using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class ConfirmationDecision
{
    /// <summary>The buyer's decision to the displayed terms.</summary>
    [JsonProperty("has_agreed")]
    public bool? HasAgreed { get; set; }
}
