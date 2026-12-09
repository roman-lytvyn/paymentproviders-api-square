using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a payment refund processed by the Square Terminal. Only supports Interac (Canadian debit network) payment refunds.</summary>
public class TerminalRefund
{
    /// <summary>A unique ID for this <c>TerminalRefund</c>.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The reference to the payment refund created by completing this <c>TerminalRefund</c>.</summary>
    [JsonProperty("refund_id")]
    public string? RefundId { get; set; }

    /// <summary>The unique ID of the payment being refunded.</summary>
    [JsonProperty("payment_id")]
    public string? PaymentId { get; set; }

    /// <summary>The reference to the Square order ID for the payment identified by the <c>payment_id</c>.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    /// <summary>The amount of money, inclusive of <c>tax_money</c>, that the <c>TerminalRefund</c> should return. This value is limited to the amount taken in the original payment minus any completed or pending refunds.</summary>
    [JsonProperty("amount_money")]
    public Money? AmountMoney { get; set; }

    /// <summary>A description of the reason for the refund.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>The unique ID of the device intended for this <c>TerminalRefund</c>. The Id can be retrieved from /v2/devices api.</summary>
    [JsonProperty("device_id")]
    public string? DeviceId { get; set; }

    /// <summary>The RFC 3339 duration, after which the refund is automatically canceled. A <c>TerminalRefund</c> that is <c>PENDING</c> is automatically <c>CANCELED</c> and has a cancellation reason of <c>TIMED_OUT</c>. Default: 5 minutes from creation. Maximum: 5 minutes</summary>
    [JsonProperty("deadline_duration")]
    public string? DeadlineDuration { get; set; }

    /// <summary>The status of the <c>TerminalRefund</c>. Options: <c>PENDING</c>, <c>IN_PROGRESS</c>, <c>CANCEL_REQUESTED</c>, <c>CANCELED</c>, or <c>COMPLETED</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Present if the status is <c>CANCELED</c>. See ActionCancelReason for possible values</summary>
    /// <seealso cref="ActionCancelReason"/>
    [JsonProperty("cancel_reason")]
    public string? CancelReason { get; set; }

    /// <summary>The time when the <c>TerminalRefund</c> was created, as an RFC 3339 timestamp.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The time when the <c>TerminalRefund</c> was last updated, as an RFC 3339 timestamp.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The ID of the application that created the refund.</summary>
    [JsonProperty("app_id")]
    public string? AppId { get; set; }

    /// <summary>The location of the device where the <c>TerminalRefund</c> was directed.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }
}
