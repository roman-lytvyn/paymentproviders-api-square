using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents additional details of a tender with <c>type</c> <c>CARD</c> or <c>SQUARE_GIFT_CARD</c></summary>
public class TenderCardDetails
{
    /// <summary>The credit card payment's current state (such as <c>AUTHORIZED</c> or <c>CAPTURED</c>). See TenderCardDetailsStatus for possible values. See TenderCardDetailsStatus for possible values</summary>
    /// <seealso cref="TenderCardDetailsStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The credit card's non-confidential details.</summary>
    [JsonProperty("card")]
    public Card? Card { get; set; }

    /// <summary>The method used to enter the card's details for the transaction. See TenderCardDetailsEntryMethod for possible values</summary>
    /// <seealso cref="TenderCardDetailsEntryMethod"/>
    [JsonProperty("entry_method")]
    public string? EntryMethod { get; set; }
}
