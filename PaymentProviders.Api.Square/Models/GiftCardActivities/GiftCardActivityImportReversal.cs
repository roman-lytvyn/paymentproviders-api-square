using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents details about an <c>IMPORT_REVERSAL</c> gift card activity type.</summary>
public class GiftCardActivityImportReversal
{
    /// <summary>The amount of money cleared from the third-party gift card when the import was reversed.</summary>
    [JsonProperty("amount_money")]
    public Money? AmountMoney { get; set; }
}
