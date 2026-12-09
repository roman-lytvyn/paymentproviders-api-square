using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Stores details about a cash refund. Contains only non-confidential information.</summary>
public class DestinationDetailsCashRefundDetails
{
    /// <summary>The amount and currency of the money supplied by the seller.</summary>
    [JsonProperty("seller_supplied_money")]
    public Money? SellerSuppliedMoney { get; set; }

    /// <summary>The amount of change due back to the seller. This read-only field is calculated from the <c>amount_money</c> and <c>seller_supplied_money</c> fields.</summary>
    [JsonProperty("change_back_money")]
    public Money? ChangeBackMoney { get; set; }
}
