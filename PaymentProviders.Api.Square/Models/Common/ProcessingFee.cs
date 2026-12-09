using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents the Square processing fee.</summary>
public class ProcessingFee
{
    /// <summary>The timestamp of when the fee takes effect, in RFC 3339 format.</summary>
    [JsonProperty("effective_at")]
    public string? EffectiveAt { get; set; }

    /// <summary>The type of fee assessed or adjusted. The fee type can be <c>INITIAL</c> or <c>ADJUSTMENT</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The fee amount, which might be negative, that is assessed or adjusted by Square. Positive values represent funds being assessed, while negative values represent funds being returned.</summary>
    [JsonProperty("amount_money")]
    public Money? AmountMoney { get; set; }
}
