using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an additional recipient (other than the merchant) receiving a portion of this tender.</summary>
public class AdditionalRecipient
{
    /// <summary>The location ID for a recipient (other than the merchant) receiving a portion of this tender.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>The description of the additional recipient.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The amount of money distributed to the recipient.</summary>
    [JsonProperty("amount_money")]
    public Money? AmountMoney { get; set; }

    /// <summary>The unique ID for the RETIRED <c>AdditionalRecipientReceivable</c> object. This field should be empty for any <c>AdditionalRecipient</c> objects created after the retirement.</summary>
    [JsonProperty("receivable_id")]
    public string? ReceivableId { get; set; }
}
