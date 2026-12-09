using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents details about an <c>IMPORT</c> gift card activity type. This activity type is used when Square imports a third-party gift card, in which case the <c>gan_source</c> of the gift card is set to <c>OTHER</c>.</summary>
public class GiftCardActivityImport
{
    /// <summary>The balance amount on the imported gift card.</summary>
    [JsonProperty("amount_money")]
    public Money? AmountMoney { get; set; }
}
