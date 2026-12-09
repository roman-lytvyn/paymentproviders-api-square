using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes a request to refund a payment using RefundPayment.</summary>
public class RefundPaymentRequest
{
    /// <summary>A unique string that identifies this <c>RefundPayment</c> request. The key can be any valid string but must be unique for every <c>RefundPayment</c> request. Keys are limited to a max of 45 characters - however, the number of allowed characters might be less than 45, if multi-byte characters are used. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The amount of money to refund. This amount cannot be more than the <c>total_money</c> value of the payment minus the total amount of all previously completed refunds for this payment. This amount must be specified in the smallest denomination of the applicable currency (for example, US dollar amounts are specified in cents). For more information, see Working with Monetary Amounts. The currency code must match the currency associated with the business that is charging the card.</summary>
    [JsonProperty("amount_money")]
    public Money? AmountMoney { get; set; }

    /// <summary>The amount of money the developer contributes to help cover the refunded amount. This amount is specified in the smallest denomination of the applicable currency (for example, US dollar amounts are specified in cents). The value cannot be more than the <c>amount_money</c>. You can specify this parameter in a refund request only if the same parameter was also included when taking the payment. This is part of the application fee scenario the API supports. For more information, see Take Payments and Collect Fees. To set this field, <c>PAYMENTS_WRITE_ADDITIONAL_RECIPIENTS</c> OAuth permission is required. For more information, see Permissions.</summary>
    [JsonProperty("app_fee_money")]
    public Money? AppFeeMoney { get; set; }

    /// <summary>Details pertaining to contributors to the refund of the application fee. The sum of the amounts in the app_fee_allocations must equal the app_fee_money amount, if present. If populated, an allocation must be present for every party that expects to contribute a portion of the refunded application fee, including the application developer.</summary>
    [JsonProperty("app_fee_allocations")]
    public List<Dictionary<string, dynamic>>? AppFeeAllocations { get; set; }

    /// <summary>The unique ID of the payment being refunded. Required when unlinked=false, otherwise must not be set.</summary>
    [JsonProperty("payment_id")]
    public string? PaymentId { get; set; }

    /// <summary>The ID indicating where funds will be refunded to. Required for unlinked refunds. For more information, see Process an Unlinked Refund. For refunds linked to Square payments, <c>destination_id</c> is usually omitted; in this case, funds will be returned to the original payment source. The field may be specified in order to request a cross-method refund to a gift card. For more information, see Cross-method refunds to gift cards.</summary>
    [JsonProperty("destination_id")]
    public string? DestinationId { get; set; }

    /// <summary>Indicates that the refund is not linked to a Square payment. If set to true, <c>destination_id</c> and <c>location_id</c> must be supplied while <c>payment_id</c> must not be provided.</summary>
    [JsonProperty("unlinked")]
    public bool? Unlinked { get; set; }

    /// <summary>The location ID associated with the unlinked refund. Required for requests specifying <c>unlinked=true</c>. Otherwise, if included when <c>unlinked=false</c>, will throw an error.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>The Customer ID of the customer associated with the refund. This is required if the <c>destination_id</c> refers to a card on file created using the Cards API. Only allowed when <c>unlinked=true</c>.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>A description of the reason for the refund.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>Used for optimistic concurrency. This opaque token identifies the current <c>Payment</c> version that the caller expects. If the server has a different version of the Payment, the update fails and a response with a VERSION_MISMATCH error is returned. If the versions match, or the field is not provided, the refund proceeds as normal.</summary>
    [JsonProperty("payment_version_token")]
    public string? PaymentVersionToken { get; set; }

    /// <summary>An optional TeamMember ID to associate with this refund.</summary>
    [JsonProperty("team_member_id")]
    public string? TeamMemberId { get; set; }

    /// <summary>Additional details required when recording an unlinked cash refund (<c>destination_id</c> is CASH).</summary>
    [JsonProperty("cash_details")]
    public DestinationDetailsCashRefundDetails? CashDetails { get; set; }

    /// <summary>Additional details required when recording an unlinked external refund (<c>destination_id</c> is EXTERNAL).</summary>
    [JsonProperty("external_details")]
    public DestinationDetailsExternalRefundDetails? ExternalDetails { get; set; }
}
