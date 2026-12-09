using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a refund processed for a Square transaction.</summary>
public class Refund
{
    /// <summary>The refund's unique ID.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The ID of the refund's associated location.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>The ID of the transaction that the refunded tender is part of.</summary>
    [JsonProperty("transaction_id")]
    public string? TransactionId { get; set; }

    /// <summary>The ID of the refunded tender.</summary>
    [JsonProperty("tender_id")]
    public string? TenderId { get; set; }

    /// <summary>The timestamp for when the refund was created, in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The reason for the refund being issued.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>The amount of money refunded to the buyer.</summary>
    [JsonProperty("amount_money")]
    public Money? AmountMoney { get; set; }

    /// <summary>The current status of the refund (<c>PENDING</c>, <c>APPROVED</c>, <c>REJECTED</c>, or <c>FAILED</c>). See RefundStatus for possible values</summary>
    /// <seealso cref="RefundStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The amount of Square processing fee money refunded to the *merchant*.</summary>
    [JsonProperty("processing_fee_money")]
    public Money? ProcessingFeeMoney { get; set; }

    /// <summary>Additional recipients (other than the merchant) receiving a portion of this refund. For example, fees assessed on a refund of a purchase by a third party integration.</summary>
    [JsonProperty("additional_recipients")]
    public List<AdditionalRecipient>? AdditionalRecipients { get; set; }
}
