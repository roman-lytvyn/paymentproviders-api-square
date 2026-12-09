using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A collection of various money amounts.</summary>
public class OrderMoneyAmounts
{
    /// <summary>The total money.</summary>
    [JsonProperty("total_money")]
    public Money? TotalMoney { get; set; }

    /// <summary>The money associated with taxes.</summary>
    [JsonProperty("tax_money")]
    public Money? TaxMoney { get; set; }

    /// <summary>The money associated with discounts.</summary>
    [JsonProperty("discount_money")]
    public Money? DiscountMoney { get; set; }

    /// <summary>The money associated with tips.</summary>
    [JsonProperty("tip_money")]
    public Money? TipMoney { get; set; }

    /// <summary>The money associated with service charges.</summary>
    [JsonProperty("service_charge_money")]
    public Money? ServiceChargeMoney { get; set; }
}
