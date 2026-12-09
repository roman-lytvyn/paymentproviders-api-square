using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents the details of a tender with <c>type</c> <c>CASH</c>.</summary>
public class TenderCashDetails
{
    /// <summary>The total amount of cash provided by the buyer, before change is given.</summary>
    [JsonProperty("buyer_tendered_money")]
    public Money? BuyerTenderedMoney { get; set; }

    /// <summary>The amount of change returned to the buyer.</summary>
    [JsonProperty("change_back_money")]
    public Money? ChangeBackMoney { get; set; }
}
