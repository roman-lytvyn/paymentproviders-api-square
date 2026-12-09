using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a payment request for an invoice. Invoices can specify a maximum of 13 payment requests, with up to 12 <c>INSTALLMENT</c> request types. For more information, see Configuring payment requests. Adding <c>INSTALLMENT</c> payment requests to an invoice requires an Invoices Plus subscription.</summary>
public class InvoicePaymentRequest
{
    /// <summary>The Square-generated ID of the payment request in an invoice.</summary>
    [JsonProperty("uid")]
    public string? Uid { get; set; }

    /// <summary>Indicates how Square processes the payment request. DEPRECATED at version 2021-01-21. Replaced by the <c>Invoice.delivery_method</c> and <c>InvoicePaymentRequest.automatic_payment_source</c> fields. One of the following is required when creating an invoice: - (Recommended) The <c>delivery_method</c> field of the invoice. To configure an automatic payment, the <c>automatic_payment_source</c> field of the payment request is also required. - This <c>request_method</c> field. Note that <c>invoice</c> objects returned in responses do not include <c>request_method</c>. See InvoiceRequestMethod for possible values</summary>
    /// <seealso cref="InvoiceRequestMethod"/>
    [JsonProperty("request_method")]
    public string? RequestMethod { get; set; }

    /// <summary>Identifies the payment request type. This type defines how the payment request amount is determined. This field is required to create a payment request. See InvoiceRequestType for possible values</summary>
    /// <seealso cref="InvoiceRequestType"/>
    [JsonProperty("request_type")]
    public string? RequestType { get; set; }

    /// <summary>The due date (in the invoice's time zone) for the payment request, in <c>YYYY-MM-DD</c> format. This field is required to create a payment request. If an <c>automatic_payment_source</c> is defined for the request, Square charges the payment source on this date. After this date, the invoice becomes overdue. For example, a payment <c>due_date</c> of 2021-03-09 with a <c>timezone</c> of America/Los\_Angeles becomes overdue at midnight on March 9 in America/Los\_Angeles (which equals a UTC timestamp of 2021-03-10T08:00:00Z).</summary>
    [JsonProperty("due_date")]
    public string? DueDate { get; set; }

    /// <summary>If the payment request specifies <c>DEPOSIT</c> or <c>INSTALLMENT</c> as the <c>request_type</c>, this indicates the request amount. You cannot specify this when <c>request_type</c> is <c>BALANCE</c> or when the payment request includes the <c>percentage_requested</c> field.</summary>
    [JsonProperty("fixed_amount_requested_money")]
    public Money? FixedAmountRequestedMoney { get; set; }

    /// <summary>Specifies the amount for the payment request in percentage: - When the payment <c>request_type</c> is <c>DEPOSIT</c>, it is the percentage of the order's total amount. - When the payment <c>request_type</c> is <c>INSTALLMENT</c>, it is the percentage of the order's total less the deposit, if requested. The sum of the <c>percentage_requested</c> in all installment payment requests must be equal to 100. You cannot specify this when the payment <c>request_type</c> is <c>BALANCE</c> or when the payment request specifies the <c>fixed_amount_requested_money</c> field.</summary>
    [JsonProperty("percentage_requested")]
    public string? PercentageRequested { get; set; }

    /// <summary>If set to true, the Square-hosted invoice page (the <c>public_url</c> field of the invoice) provides a place for the customer to pay a tip. This field is allowed only on the final payment request and the payment <c>request_type</c> must be <c>BALANCE</c> or <c>INSTALLMENT</c>.</summary>
    [JsonProperty("tipping_enabled")]
    public bool? TippingEnabled { get; set; }

    /// <summary>The payment method for an automatic payment. The default value is <c>NONE</c>. See InvoiceAutomaticPaymentSource for possible values</summary>
    /// <seealso cref="InvoiceAutomaticPaymentSource"/>
    [JsonProperty("automatic_payment_source")]
    public string? AutomaticPaymentSource { get; set; }

    /// <summary>The ID of the credit or debit card on file to charge for the payment request. To get the cards on file for a customer, call ListCards and include the <c>customer_id</c> of the invoice recipient.</summary>
    [JsonProperty("card_id")]
    public string? CardId { get; set; }

    /// <summary>A list of one or more reminders to send for the payment request.</summary>
    [JsonProperty("reminders")]
    public List<InvoicePaymentReminder>? Reminders { get; set; }

    /// <summary>The amount of the payment request, computed using the order amount and information from the various payment request fields (<c>request_type</c>, <c>fixed_amount_requested_money</c>, and <c>percentage_requested</c>).</summary>
    [JsonProperty("computed_amount_money")]
    public Money? ComputedAmountMoney { get; set; }

    /// <summary>The amount of money already paid for the specific payment request. This amount might include a rounding adjustment if the most recent invoice payment was in cash in a currency that rounds cash payments (such as, <c>CAD</c> or <c>AUD</c>).</summary>
    [JsonProperty("total_completed_amount_money")]
    public Money? TotalCompletedAmountMoney { get; set; }

    /// <summary>If the most recent payment was a cash payment in a currency that rounds cash payments (such as, <c>CAD</c> or <c>AUD</c>) and the payment is rounded from <c>computed_amount_money</c> in the payment request, then this field specifies the rounding adjustment applied. This amount might be negative.</summary>
    [JsonProperty("rounding_adjustment_included_money")]
    public Money? RoundingAdjustmentIncludedMoney { get; set; }
}
