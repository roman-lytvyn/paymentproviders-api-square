using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CheckoutOptions
{
    /// <summary>Indicates whether the payment allows tipping.</summary>
    [JsonProperty("allow_tipping")]
    public bool? AllowTipping { get; set; }

    /// <summary>The custom fields requesting information from the buyer.</summary>
    [JsonProperty("custom_fields")]
    public List<CustomField>? CustomFields { get; set; }

    /// <summary>The ID of the subscription plan for the buyer to pay and subscribe. For more information, see Subscription Plan Checkout.</summary>
    [JsonProperty("subscription_plan_id")]
    public string? SubscriptionPlanId { get; set; }

    /// <summary>The confirmation page URL to redirect the buyer to after Square processes the payment.</summary>
    [JsonProperty("redirect_url")]
    public string? RedirectUrl { get; set; }

    /// <summary>The email address that buyers can use to contact the seller.</summary>
    [JsonProperty("merchant_support_email")]
    public string? MerchantSupportEmail { get; set; }

    /// <summary>Indicates whether to include the address fields in the payment form.</summary>
    [JsonProperty("ask_for_shipping_address")]
    public bool? AskForShippingAddress { get; set; }

    /// <summary>The methods allowed for buyers during checkout.</summary>
    [JsonProperty("accepted_payment_methods")]
    public AcceptedPaymentMethods? AcceptedPaymentMethods { get; set; }

    /// <summary>The amount of money that the developer is taking as a fee for facilitating the payment on behalf of the seller. The amount cannot be more than 90% of the total amount of the payment. The amount must be specified in the smallest denomination of the applicable currency (for example, US dollar amounts are specified in cents). For more information, see Working with Monetary Amounts. The fee currency code must match the currency associated with the seller that is accepting the payment. The application must be from a developer account in the same country and using the same currency code as the seller. For more information about the application fee scenario, see Take Payments and Collect Fees. To set this field, <c>PAYMENTS_WRITE_ADDITIONAL_RECIPIENTS</c> OAuth permission is required. For more information, see Permissions.</summary>
    [JsonProperty("app_fee_money")]
    public Money? AppFeeMoney { get; set; }

    /// <summary>The fee associated with shipping to be applied to the <c>Order</c> as a service charge.</summary>
    [JsonProperty("shipping_fee")]
    public ShippingFee? ShippingFee { get; set; }

    /// <summary>Indicates whether to include the <c>Add coupon</c> section for the buyer to provide a Square marketing coupon in the payment form.</summary>
    [JsonProperty("enable_coupon")]
    public bool? EnableCoupon { get; set; }

    /// <summary>Indicates whether to include the <c>REWARDS</c> section for the buyer to opt in to loyalty, redeem rewards in the payment form, or both.</summary>
    [JsonProperty("enable_loyalty")]
    public bool? EnableLoyalty { get; set; }

    /// <summary>Indicates how the buyer's phone number is collected on the checkout page. When <c>REQUIRED</c> (default), the buyer must provide a phone number to complete checkout. When <c>OPTIONAL</c>, the phone field is shown but not required. When <c>HIDDEN</c>, the field is not shown. Leaving this field unset preserves the historical behavior (<c>REQUIRED</c>). See PhoneCollection for possible values</summary>
    /// <seealso cref="CheckoutOptionsPhoneCollection"/>
    [JsonProperty("phone_collection")]
    public string? PhoneCollection { get; set; }
}
