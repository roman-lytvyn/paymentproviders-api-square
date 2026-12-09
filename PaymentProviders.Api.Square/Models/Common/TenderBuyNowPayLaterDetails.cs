using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents the details of a tender with <c>type</c> <c>BUY_NOW_PAY_LATER</c>.</summary>
public class TenderBuyNowPayLaterDetails
{
    /// <summary>The Buy Now Pay Later brand. See Brand for possible values</summary>
    /// <seealso cref="TenderBuyNowPayLaterDetailsBrand"/>
    [JsonProperty("buy_now_pay_later_brand")]
    public string? BuyNowPayLaterBrand { get; set; }

    /// <summary>The buy now pay later payment's current state (such as <c>AUTHORIZED</c> or <c>CAPTURED</c>). See TenderBuyNowPayLaterDetailsStatus for possible values. See Status for possible values</summary>
    /// <seealso cref="TenderBuyNowPayLaterDetailsStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
