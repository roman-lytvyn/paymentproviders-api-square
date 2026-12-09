using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a payout fee that can incur as part of a payout.</summary>
public class PayoutFee
{
    /// <summary>The money amount of the payout fee.</summary>
    [JsonProperty("amount_money")]
    public Money? AmountMoney { get; set; }

    /// <summary>The timestamp of when the fee takes effect, in RFC 3339 format.</summary>
    [JsonProperty("effective_at")]
    public string? EffectiveAt { get; set; }

    /// <summary>The type of fee assessed as part of the payout. See PayoutFeeType for possible values</summary>
    /// <seealso cref="PayoutFeeType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
