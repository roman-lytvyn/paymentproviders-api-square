using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a CalculateLoyaltyPoints request.</summary>
public class CalculateLoyaltyPointsRequest
{
    /// <summary>The order ID for which to calculate the points. Specify this field if your application uses the Orders API to process orders. Otherwise, specify the <c>transaction_amount_money</c>.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    /// <summary>The purchase amount for which to calculate the points. Specify this field if your application does not use the Orders API to process orders. Otherwise, specify the <c>order_id</c>.</summary>
    [JsonProperty("transaction_amount_money")]
    public Money? TransactionAmountMoney { get; set; }

    /// <summary>The ID of the target loyalty account. Optionally specify this field if your application uses the Orders API to process orders. If specified, the <c>promotion_points</c> field in the response shows the number of points the buyer would earn from the purchase. In this case, Square uses the account ID to determine whether the promotion's <c>trigger_limit</c> (the maximum number of times that a buyer can trigger the promotion) has been reached. If not specified, the <c>promotion_points</c> field shows the number of points the purchase qualifies for regardless of the trigger limit.</summary>
    [JsonProperty("loyalty_account_id")]
    public string? LoyaltyAccountId { get; set; }
}
