using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines input parameters in a request to the CreateSubscription endpoint.</summary>
public class CreateSubscriptionRequest
{
    /// <summary>A unique string that identifies this <c>CreateSubscription</c> request. If you do not provide a unique string (or provide an empty string as the value), the endpoint treats each request as independent. For more information, see Idempotency keys.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The ID of the location the subscription is associated with.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>The ID of the subscription plan variation created using the Catalog API.</summary>
    [JsonProperty("plan_variation_id")]
    public string? PlanVariationId { get; set; }

    /// <summary>The ID of the customer subscribing to the subscription plan variation.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>The <c>YYYY-MM-DD</c>-formatted date to start the subscription. If it is unspecified, the subscription starts immediately.</summary>
    [JsonProperty("start_date")]
    public string? StartDate { get; set; }

    /// <summary>The <c>YYYY-MM-DD</c>-formatted date when the newly created subscription is scheduled for cancellation. This date overrides the cancellation date set in the plan variation configuration. If the cancellation date is earlier than the end date of a subscription cycle, the subscription stops at the canceled date and the subscriber is sent a prorated invoice at the beginning of the canceled cycle. When the subscription plan of the newly created subscription has a fixed number of cycles and the <c>canceled_date</c> occurs before the subscription plan completes, the specified <c>canceled_date</c> sets the date when the subscription stops through the end of the last cycle.</summary>
    [JsonProperty("canceled_date")]
    public string? CanceledDate { get; set; }

    /// <summary>The tax to add when billing the subscription. The percentage is expressed in decimal form, using a <c>'.'</c> as the decimal separator and without a <c>'%'</c> sign. For example, a value of 7.5 corresponds to 7.5%.</summary>
    [JsonProperty("tax_percentage")]
    public string? TaxPercentage { get; set; }

    /// <summary>A custom price which overrides the cost of a subscription plan variation with <c>STATIC</c> pricing. This field does not affect itemized subscriptions with <c>RELATIVE</c> pricing. Instead, you should edit the Subscription's order template.</summary>
    [JsonProperty("price_override_money")]
    public Money? PriceOverrideMoney { get; set; }

    /// <summary>The ID of the subscriber's card to charge. If it is not specified, the subscriber receives an invoice via email with a link to pay for their subscription.</summary>
    [JsonProperty("card_id")]
    public string? CardId { get; set; }

    /// <summary>The timezone that is used in date calculations for the subscription. If unset, defaults to the location timezone. If a timezone is not configured for the location, defaults to "America/New_York". Format: the IANA Timezone Database identifier for the location timezone. For a list of time zones, see List of tz database time zones.</summary>
    [JsonProperty("timezone")]
    public string? Timezone { get; set; }

    /// <summary>The origination details of the subscription.</summary>
    [JsonProperty("source")]
    public SubscriptionSource? Source { get; set; }

    /// <summary>The day-of-the-month to change the billing date to.</summary>
    [JsonProperty("monthly_billing_anchor_date")]
    public long? MonthlyBillingAnchorDate { get; set; }

    /// <summary>array of phases for this subscription</summary>
    [JsonProperty("phases")]
    public List<Phase>? Phases { get; set; }
}
