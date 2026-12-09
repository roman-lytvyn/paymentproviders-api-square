using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class DestinationDetailsCardRefundDetails
{
    /// <summary>The card's non-confidential details.</summary>
    [JsonProperty("card")]
    public Card? Card { get; set; }

    /// <summary>The method used to enter the card's details for the refund. The method can be <c>KEYED</c>, <c>SWIPED</c>, <c>EMV</c>, <c>ON_FILE</c>, or <c>CONTACTLESS</c>.</summary>
    [JsonProperty("entry_method")]
    public string? EntryMethod { get; set; }

    /// <summary>The authorization code provided by the issuer when a refund is approved.</summary>
    [JsonProperty("auth_result_code")]
    public string? AuthResultCode { get; set; }
}
