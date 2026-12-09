using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a subscription purchased by a customer. For more information, see Manage Subscriptions.</summary>
public class Subscription
{
    /// <summary>The Square-assigned ID of the subscription.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The ID of the location associated with the subscription.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>The ID of the subscribed-to subscription plan variation.</summary>
    [JsonProperty("plan_variation_id")]
    public string? PlanVariationId { get; set; }

    /// <summary>The ID of the subscribing customer profile.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>The <c>YYYY-MM-DD</c>-formatted date (for example, 2013-01-15) to start the subscription.</summary>
    [JsonProperty("start_date")]
    public string? StartDate { get; set; }

    /// <summary>The <c>YYYY-MM-DD</c>-formatted date (for example, 2013-01-15) to cancel the subscription, when the subscription status changes to <c>CANCELED</c> and the subscription billing stops. If this field is not set, the subscription ends according its subscription plan. This field cannot be updated, other than being cleared.</summary>
    [JsonProperty("canceled_date")]
    public string? CanceledDate { get; set; }

    /// <summary>The <c>YYYY-MM-DD</c>-formatted date up to when the subscriber is invoiced for the subscription. After the invoice is sent for a given billing period, this date will be the last day of the billing period. For example, suppose for the month of May a subscriber gets an invoice (or charged the card) on May 1. For the monthly billing scenario, this date is then set to May 31.</summary>
    [JsonProperty("charged_through_date")]
    public string? ChargedThroughDate { get; set; }

    /// <summary>The current status of the subscription. See SubscriptionStatus for possible values</summary>
    /// <seealso cref="SubscriptionStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The tax amount applied when billing the subscription. The percentage is expressed in decimal form, using a <c>'.'</c> as the decimal separator and without a <c>'%'</c> sign. For example, a value of <c>7.5</c> corresponds to 7.5%.</summary>
    [JsonProperty("tax_percentage")]
    public string? TaxPercentage { get; set; }

    /// <summary>The IDs of the invoices created for the subscription, listed in order when the invoices were created (newest invoices appear first).</summary>
    [JsonProperty("invoice_ids")]
    public List<string>? InvoiceIds { get; set; }

    /// <summary>A custom price which overrides the cost of a subscription plan variation with <c>STATIC</c> pricing. This field does not affect itemized subscriptions with <c>RELATIVE</c> pricing. Instead, you should edit the Subscription's order template.</summary>
    [JsonProperty("price_override_money")]
    public Money? PriceOverrideMoney { get; set; }

    /// <summary>The version of the object. When updating an object, the version supplied must match the version in the database, otherwise the write will be rejected as conflicting.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }

    /// <summary>The timestamp when the subscription was created, in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The ID of the subscriber's card used to charge for the subscription.</summary>
    [JsonProperty("card_id")]
    public string? CardId { get; set; }

    /// <summary>Timezone that will be used in date calculations for the subscription. Defaults to the timezone of the location based on <c>location_id</c>. Format: the IANA Timezone Database identifier for the location timezone (for example, <c>America/Los_Angeles</c>).</summary>
    [JsonProperty("timezone")]
    public string? Timezone { get; set; }

    /// <summary>The origination details of the subscription.</summary>
    [JsonProperty("source")]
    public SubscriptionSource? Source { get; set; }

    /// <summary>The list of scheduled actions on this subscription. It is set only in the response from RetrieveSubscription with the query parameter of <c>include=actions</c> or from SearchSubscriptions with the input parameter of <c>include:["actions"]</c>.</summary>
    [JsonProperty("actions")]
    public List<SubscriptionAction>? Actions { get; set; }

    /// <summary>The day of the month on which the subscription will issue invoices and publish orders.</summary>
    [JsonProperty("monthly_billing_anchor_date")]
    public long? MonthlyBillingAnchorDate { get; set; }

    /// <summary>array of phases for this subscription</summary>
    [JsonProperty("phases")]
    public List<Phase>? Phases { get; set; }

    /// <summary>The <c>YYYY-MM-DD</c>-formatted date when the subscription enters a terminal state.</summary>
    [JsonProperty("completed_date")]
    public string? CompletedDate { get; set; }
}
