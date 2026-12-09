using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an amount of money. <c>Money</c> fields can be signed or unsigned. Fields that do not explicitly define whether they are signed or unsigned are considered unsigned and can only hold positive amounts. For signed fields, the sign of the value indicates the purpose of the money transfer. See Working with Monetary Amounts for more information.</summary>
public class Money
{
    /// <summary>The amount of money, in the smallest denomination of the currency indicated by <c>currency</c>. For example, when <c>currency</c> is <c>USD</c>, <c>amount</c> is in cents. Monetary amounts can be positive or negative. See the specific field description to determine the meaning of the sign in a particular case.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>The type of currency, in __ISO 4217 format__. For example, the currency code for US dollars is <c>USD</c>. See Currency for possible values. See Currency for possible values</summary>
    /// <seealso cref="Currency"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
