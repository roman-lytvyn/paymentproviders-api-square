using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Stores details about a cash payment. Contains only non-confidential information. For more information, see Take Cash Payments.</summary>
public class CashPaymentDetails
{
    /// <summary>The amount and currency of the money supplied by the buyer.</summary>
    [JsonProperty("buyer_supplied_money")]
    public Money? BuyerSuppliedMoney { get; set; }

    /// <summary>The amount of change due back to the buyer. This read-only field is calculated from the <c>amount_money</c> and <c>buyer_supplied_money</c> fields.</summary>
    [JsonProperty("change_back_money")]
    public Money? ChangeBackMoney { get; set; }
}
