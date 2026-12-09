using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The payment methods that customers can use to pay an invoice on the Square-hosted invoice payment page.</summary>
public class InvoiceAcceptedPaymentMethods
{
    /// <summary>Indicates whether credit card or debit card payments are accepted. The default value is <c>false</c>.</summary>
    [JsonProperty("card")]
    public bool? Card { get; set; }

    /// <summary>Indicates whether Square gift card payments are accepted. The default value is <c>false</c>.</summary>
    [JsonProperty("square_gift_card")]
    public bool? SquareGiftCard { get; set; }

    /// <summary>Indicates whether ACH bank transfer payments are accepted. The default value is <c>false</c>.</summary>
    [JsonProperty("bank_account")]
    public bool? BankAccount { get; set; }

    /// <summary>Indicates whether Afterpay (also known as Clearpay) payments are accepted. The default value is <c>false</c>. This option is allowed only for invoices that have a single payment request of the <c>BALANCE</c> type. This payment method is supported if the seller account accepts Afterpay payments and the seller location is in a country where Afterpay invoice payments are supported. As a best practice, consider enabling an additional payment method when allowing <c>buy_now_pay_later</c> payments. For more information, including detailed requirements and processing limits, see Buy Now Pay Later payments with Afterpay.</summary>
    [JsonProperty("buy_now_pay_later")]
    public bool? BuyNowPayLater { get; set; }

    /// <summary>Indicates whether Cash App payments are accepted. The default value is <c>false</c>. This payment method is supported only for seller locations in the United States.</summary>
    [JsonProperty("cash_app_pay")]
    public bool? CashAppPay { get; set; }
}
