using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes delivery details of an order fulfillment.</summary>
public class FulfillmentDeliveryDetails
{
    /// <summary>The contact information for the person to receive the fulfillment.</summary>
    [JsonProperty("recipient")]
    public FulfillmentRecipient? Recipient { get; set; }

    /// <summary>Indicates the fulfillment delivery schedule type. If <c>SCHEDULED</c>, then <c>deliver_at</c> is required. The default is <c>SCHEDULED</c>. See OrderFulfillmentDeliveryDetailsScheduleType for possible values</summary>
    /// <seealso cref="FulfillmentDeliveryDetailsOrderFulfillmentDeliveryDetailsScheduleType"/>
    [JsonProperty("schedule_type")]
    public string? ScheduleType { get; set; }

    /// <summary>The timestamp indicating when the fulfillment was placed. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z"). Must be in RFC 3339 timestamp format, e.g., "2016-09-04T23:59:33.123Z".</summary>
    [JsonProperty("placed_at")]
    public string? PlacedAt { get; set; }

    /// <summary>The timestamp that represents the start of the delivery period. The application can set this field while the fulfillment <c>state</c> is <c>PROPOSED</c>, <c>RESERVED</c>, or <c>PREPARED</c> (any time before the terminal state such as <c>COMPLETED</c>, <c>CANCELED</c>, and <c>FAILED</c>). The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z"). For fulfillments with the schedule type <c>ASAP</c>, this is automatically set to the current time plus <c>prep_time_duration</c>, if available.</summary>
    [JsonProperty("deliver_at")]
    public string? DeliverAt { get; set; }

    /// <summary>The duration needed to prepare and deliver this fulfillment. The duration must be in RFC 3339 format (for example, "PT30M" for 30 minutes). Don't confuse "M" for months with "M" for minutes. "P5M" means 5 months, while "PT5M" means 5 minutes.</summary>
    [JsonProperty("prep_time_duration")]
    public string? PrepTimeDuration { get; set; }

    /// <summary>The duration after <c>deliver_at</c> in which to deliver the order. Applications can set this field when the fulfillment <c>state</c> is <c>PROPOSED</c>, <c>RESERVED</c>, or <c>PREPARED</c> (any time before the terminal state such as <c>COMPLETED</c>, <c>CANCELED</c>, and <c>FAILED</c>). The duration must be in RFC 3339 format (for example, "PT30M" for 30 minutes). Don't confuse "M" for months with "M" for minutes. "P5M" means 5 months, while "PT5M" means 5 minutes.</summary>
    [JsonProperty("delivery_window_duration")]
    public string? DeliveryWindowDuration { get; set; }

    /// <summary>Provides additional instructions about the delivery fulfillment. It is displayed in the Square Point of Sale application and set by the API.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }

    /// <summary>The timestamp indicates when the seller completed the fulfillment. This field is automatically set when fulfillment <c>state</c> changes to <c>COMPLETED</c>. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("completed_at")]
    public string? CompletedAt { get; set; }

    /// <summary>The timestamp indicates when the seller started processing the fulfillment. This field is automatically set when the fulfillment <c>state</c> changes to <c>RESERVED</c>. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("in_progress_at")]
    public string? InProgressAt { get; set; }

    /// <summary>The timestamp indicating when the fulfillment was rejected. This field is automatically set when the fulfillment <c>state</c> changes to <c>FAILED</c>. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("rejected_at")]
    public string? RejectedAt { get; set; }

    /// <summary>The timestamp indicating when the seller marked the fulfillment as ready for courier pickup. This field is automatically set when the fulfillment <c>state</c> changes to PREPARED. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("ready_at")]
    public string? ReadyAt { get; set; }

    /// <summary>The timestamp indicating when the fulfillment was delivered to the recipient. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("delivered_at")]
    public string? DeliveredAt { get; set; }

    /// <summary>The timestamp indicating when the fulfillment was canceled. This field is automatically set when the fulfillment <c>state</c> changes to <c>CANCELED</c>. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("canceled_at")]
    public string? CanceledAt { get; set; }

    /// <summary>The delivery cancellation reason. Max length: 100 characters.</summary>
    [JsonProperty("cancel_reason")]
    public string? CancelReason { get; set; }

    /// <summary>The timestamp indicating when an order can be picked up by the courier for delivery. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("courier_pickup_at")]
    public string? CourierPickupAt { get; set; }

    /// <summary>The duration after <c>courier_pickup_at</c> in which the courier should pick up the order. The duration must be in RFC 3339 format (for example, "PT30M" for 30 minutes). Don't confuse "M" for months with "M" for minutes. "P5M" means 5 months, while "PT5M" means 5 minutes.</summary>
    [JsonProperty("courier_pickup_window_duration")]
    public string? CourierPickupWindowDuration { get; set; }

    /// <summary>Whether the delivery is preferred to be no contact.</summary>
    [JsonProperty("is_no_contact_delivery")]
    public bool? IsNoContactDelivery { get; set; }

    /// <summary>A note to provide additional instructions about how to deliver the order.</summary>
    [JsonProperty("dropoff_notes")]
    public string? DropoffNotes { get; set; }

    /// <summary>The name of the courier provider.</summary>
    [JsonProperty("courier_provider_name")]
    public string? CourierProviderName { get; set; }

    /// <summary>The support phone number of the courier.</summary>
    [JsonProperty("courier_support_phone_number")]
    public string? CourierSupportPhoneNumber { get; set; }

    /// <summary>The identifier for the delivery created by Square.</summary>
    [JsonProperty("square_delivery_id")]
    public string? SquareDeliveryId { get; set; }

    /// <summary>The identifier for the delivery created by the third-party courier service.</summary>
    [JsonProperty("external_delivery_id")]
    public string? ExternalDeliveryId { get; set; }

    /// <summary>The flag to indicate the delivery is managed by a third party (ie DoorDash), which means we may not receive all recipient information for PII purposes.</summary>
    [JsonProperty("managed_delivery")]
    public bool? ManagedDelivery { get; set; }
}
