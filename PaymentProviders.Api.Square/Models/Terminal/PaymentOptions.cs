using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class PaymentOptions
{
    /// <summary>Indicates whether the <c>Payment</c> objects created from this <c>TerminalCheckout</c> are automatically <c>COMPLETED</c> or left in an <c>APPROVED</c> state for later modification. Default: true</summary>
    [JsonProperty("autocomplete")]
    public bool? Autocomplete { get; set; }

    /// <summary>The duration of time after the payment's creation when Square automatically resolves the payment. This automatic resolution applies only to payments that do not reach a terminal state (<c>COMPLETED</c> or <c>CANCELED</c>) before the <c>delay_duration</c> time period. This parameter should be specified as a time duration, in RFC 3339 format, with a minimum value of 1 minute and a maximum value of 36 hours. This feature is only supported for card payments, and all payments will be considered card-present. This parameter can only be set for a delayed capture payment (<c>autocomplete=false</c>). For more information, see Delayed Capture. Default: "PT36H" (36 hours) from the creation time</summary>
    [JsonProperty("delay_duration")]
    public string? DelayDuration { get; set; }

    /// <summary>If set to <c>true</c> and charging a Square Gift Card, a payment might be returned with <c>amount_money</c> equal to less than what was requested. For example, a request for $20 when charging a Square Gift Card with a balance of $5 results in an APPROVED payment of $5. You might choose to prompt the buyer for an additional payment to cover the remainder or cancel the Gift Card payment. This parameter can only be set for a delayed capture payment (<c>autocomplete=false</c>). For more information, see Take Partial Payments. Default: false</summary>
    [JsonProperty("accept_partial_authorization")]
    public bool? AcceptPartialAuthorization { get; set; }

    /// <summary>The action to be applied to the <c>Payment</c> when the delay_duration has elapsed. The action must be CANCEL or COMPLETE. The action cannot be set to COMPLETE if an <c>order_id</c> is present on the TerminalCheckout. This parameter can only be set for a delayed capture payment (<c>autocomplete=false</c>). For more information, see Delayed Capture. Default: CANCEL See DelayAction for possible values</summary>
    /// <seealso cref="PaymentOptionsDelayAction"/>
    [JsonProperty("delay_action")]
    public string? DelayAction { get; set; }
}
