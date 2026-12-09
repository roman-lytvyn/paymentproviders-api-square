using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Stores information about an invoice. You use the Invoices API to create and manage invoices. For more information, see Invoices API Overview.</summary>
public class Invoice
{
    /// <summary>The Square-assigned ID of the invoice.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The Square-assigned version number, which is incremented each time an update is committed to the invoice.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }

    /// <summary>The ID of the location that this invoice is associated with. If specified in a <c>CreateInvoice</c> request, the value must match the <c>location_id</c> of the associated order.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>The ID of the order for which the invoice is created. This field is required when creating an invoice, and the order must be in the <c>OPEN</c> state. To view the line items and other information for the associated order, call the RetrieveOrder endpoint using the order ID.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    /// <summary>The customer who receives the invoice. This customer data is displayed on the invoice and used by Square to deliver the invoice. This field is required to publish an invoice, and it must specify the <c>customer_id</c>.</summary>
    [JsonProperty("primary_recipient")]
    public InvoiceRecipient? PrimaryRecipient { get; set; }

    /// <summary>The payment schedule for the invoice, represented by one or more payment requests that define payment settings, such as amount due and due date. An invoice supports the following payment request combinations: - One balance - One deposit with one balance - 2–12 installments - One deposit with 2–12 installments This field is required when creating an invoice. It must contain at least one payment request. All payment requests for the invoice must equal the total order amount. For more information, see Configuring payment requests. Adding <c>INSTALLMENT</c> payment requests to an invoice requires an Invoices Plus subscription.</summary>
    [JsonProperty("payment_requests")]
    public List<InvoicePaymentRequest>? PaymentRequests { get; set; }

    /// <summary>The delivery method that Square uses to send the invoice, reminders, and receipts to the customer. After the invoice is published, Square processes the invoice based on the delivery method and payment request settings, either immediately or on the <c>scheduled_at</c> date, if specified. For example, Square might send the invoice or receipt for an automatic payment. For invoices with automatic payments, this field must be set to <c>EMAIL</c>. One of the following is required when creating an invoice: - (Recommended) This <c>delivery_method</c> field. To configure an automatic payment, the <c>automatic_payment_source</c> field of the payment request is also required. - The deprecated <c>request_method</c> field of the payment request. Note that <c>invoice</c> objects returned in responses do not include <c>request_method</c>. See InvoiceDeliveryMethod for possible values</summary>
    /// <seealso cref="InvoiceDeliveryMethod"/>
    [JsonProperty("delivery_method")]
    public string? DeliveryMethod { get; set; }

    /// <summary>A user-friendly invoice number that is displayed on the invoice. The value is unique within a location. If not provided when creating an invoice, Square assigns a value. It increments from 1 and is padded with zeros making it 7 characters long (for example, 0000001 and 0000002).</summary>
    [JsonProperty("invoice_number")]
    public string? InvoiceNumber { get; set; }

    /// <summary>The title of the invoice, which is displayed on the invoice.</summary>
    [JsonProperty("title")]
    public string? Title { get; set; }

    /// <summary>The description of the invoice, which is displayed on the invoice.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The timestamp when the invoice is scheduled for processing, in RFC 3339 format. After the invoice is published, Square processes the invoice on the specified date, according to the delivery method and payment request settings. If the field is not set, Square processes the invoice immediately after it is published.</summary>
    [JsonProperty("scheduled_at")]
    public string? ScheduledAt { get; set; }

    /// <summary>A temporary link to the Square-hosted payment page where the customer can pay the invoice. If the link expires, customers can provide the email address or phone number associated with the invoice and request a new link directly from the expired payment page. This field is added after the invoice is published and reaches the scheduled date (if one is defined).</summary>
    [JsonProperty("public_url")]
    public string? PublicUrl { get; set; }

    /// <summary>The current amount due for the invoice. In addition to the amount due on the next payment request, this includes any overdue payment amounts.</summary>
    [JsonProperty("next_payment_amount_money")]
    public Money? NextPaymentAmountMoney { get; set; }

    /// <summary>The status of the invoice. See InvoiceStatus for possible values</summary>
    /// <seealso cref="InvoiceStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The time zone used to interpret calendar dates on the invoice, such as <c>due_date</c>. When an invoice is created, this field is set to the <c>timezone</c> specified for the seller location. The value cannot be changed. For example, a payment <c>due_date</c> of 2021-03-09 with a <c>timezone</c> of America/Los\_Angeles becomes overdue at midnight on March 9 in America/Los\_Angeles (which equals a UTC timestamp of 2021-03-10T08:00:00Z).</summary>
    [JsonProperty("timezone")]
    public string? Timezone { get; set; }

    /// <summary>The timestamp when the invoice was created, in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The timestamp when the invoice was last updated, in RFC 3339 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The payment methods that customers can use to pay the invoice on the Square-hosted invoice page. This setting is independent of any automatic payment requests for the invoice. This field is required when creating an invoice and must set at least one payment method to <c>true</c>.</summary>
    [JsonProperty("accepted_payment_methods")]
    public InvoiceAcceptedPaymentMethods? AcceptedPaymentMethods { get; set; }

    /// <summary>Additional seller-defined fields that are displayed on the invoice. For more information, see Custom fields. Adding custom fields to an invoice requires an Invoices Plus subscription. Max: 2 custom fields</summary>
    [JsonProperty("custom_fields")]
    public List<InvoiceCustomField>? CustomFields { get; set; }

    /// <summary>The ID of the subscription associated with the invoice. This field is present only on subscription billing invoices.</summary>
    [JsonProperty("subscription_id")]
    public string? SubscriptionId { get; set; }

    /// <summary>The date of the sale or the date that the service is rendered, in <c>YYYY-MM-DD</c> format. This field can be used to specify a past or future date which is displayed on the invoice.</summary>
    [JsonProperty("sale_or_service_date")]
    public string? SaleOrServiceDate { get; set; }

    /// <summary>France only. The payment terms and conditions that are displayed on the invoice. For more information, see Payment conditions. For countries other than France, Square returns an <c>INVALID_REQUEST_ERROR</c> with a <c>BAD_REQUEST</c> code and "Payment conditions are not supported for this location's country" detail if this field is included in <c>CreateInvoice</c> or <c>UpdateInvoice</c> requests.</summary>
    [JsonProperty("payment_conditions")]
    public string? PaymentConditions { get; set; }

    /// <summary>Indicates whether to allow a customer to save a credit or debit card as a card on file or a bank transfer as a bank account on file. If <c>true</c>, Square displays a __Save my card on file__ or __Save my bank on file__ checkbox on the invoice payment page. Stored payment information can be used for future automatic payments. The default value is <c>false</c>.</summary>
    [JsonProperty("store_payment_method_enabled")]
    public bool? StorePaymentMethodEnabled { get; set; }

    /// <summary>Metadata about the attachments on the invoice. Invoice attachments are managed using the CreateInvoiceAttachment and DeleteInvoiceAttachment endpoints.</summary>
    [JsonProperty("attachments")]
    public List<InvoiceAttachment>? Attachments { get; set; }

    /// <summary>The ID of the team member who created the invoice. This field is present only on invoices created in the Square Dashboard or Square Invoices app by a logged-in team member.</summary>
    [JsonProperty("creator_team_member_id")]
    public string? CreatorTeamMemberId { get; set; }
}
