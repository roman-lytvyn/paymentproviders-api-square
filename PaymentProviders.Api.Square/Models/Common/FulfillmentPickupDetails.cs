using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Contains details necessary to fulfill a pickup order.</summary>
public class FulfillmentPickupDetails
{
    /// <summary>Information about the person to pick up this fulfillment from a physical location.</summary>
    [JsonProperty("recipient")]
    public FulfillmentRecipient? Recipient { get; set; }

    /// <summary>The timestamp indicating when this fulfillment expires if it is not marked in progress. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z"). The expiration time can only be set up to 7 days in the future. If <c>expires_at</c> is not set, any new payments attached to the order are automatically completed.</summary>
    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    /// <summary>The duration after which an in-progress pickup fulfillment is automatically moved to the <c>COMPLETED</c> state. The duration must be in RFC 3339 format (for example, "PT4H" for 4 hours). If not set, this pickup fulfillment remains in progress until it is canceled or completed.</summary>
    [JsonProperty("auto_complete_duration")]
    public string? AutoCompleteDuration { get; set; }

    /// <summary>The schedule type of the pickup fulfillment. Defaults to <c>SCHEDULED</c>. See FulfillmentPickupDetailsScheduleType for possible values</summary>
    /// <seealso cref="FulfillmentPickupDetailsScheduleType"/>
    [JsonProperty("schedule_type")]
    public string? ScheduleType { get; set; }

    /// <summary>The timestamp that represents the start of the pickup window. Must be in RFC 3339 timestamp format, e.g., "2016-09-04T23:59:33.123Z". For fulfillments with the schedule type <c>ASAP</c>, this is automatically set to the current time plus <c>prep_time_duration</c>, if available.</summary>
    [JsonProperty("pickup_at")]
    public string? PickupAt { get; set; }

    /// <summary>The duration in which the order should be picked up after the <c>pickup_at</c> timestamp. The duration must be in RFC 3339 format (for example, "PT30M" for 30 minutes). Don't confuse "M" for months with "M" for minutes. "P5M" means 5 months, while "PT5M" means 5 minutes. Can be used as an informational guideline for merchants.</summary>
    [JsonProperty("pickup_window_duration")]
    public string? PickupWindowDuration { get; set; }

    /// <summary>The duration needed to prepare this fulfillment. The duration must be in RFC 3339 format (for example, "PT30M" for 30 minutes). Don't confuse "M" for months with "M" for minutes. "P5M" means 5 months, while "PT5M" means 5 minutes.</summary>
    [JsonProperty("prep_time_duration")]
    public string? PrepTimeDuration { get; set; }

    /// <summary>A note to provide additional instructions about the pickup fulfillment displayed in the Square Point of Sale application and set by the API.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }

    /// <summary>The timestamp indicating when the fulfillment was placed. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("placed_at")]
    public string? PlacedAt { get; set; }

    /// <summary>The timestamp indicating when the fulfillment was marked in progress. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("accepted_at")]
    public string? AcceptedAt { get; set; }

    /// <summary>The timestamp indicating when the fulfillment was rejected. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("rejected_at")]
    public string? RejectedAt { get; set; }

    /// <summary>The timestamp indicating when the fulfillment is marked as ready for pickup. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("ready_at")]
    public string? ReadyAt { get; set; }

    /// <summary>The timestamp indicating when the fulfillment expired. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("expired_at")]
    public string? ExpiredAt { get; set; }

    /// <summary>The timestamp indicating when the fulfillment was picked up by the recipient. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("picked_up_at")]
    public string? PickedUpAt { get; set; }

    /// <summary>The timestamp indicating when the fulfillment was canceled. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("canceled_at")]
    public string? CanceledAt { get; set; }

    /// <summary>A description of why the pickup was canceled. The maximum length: 100 characters.</summary>
    [JsonProperty("cancel_reason")]
    public string? CancelReason { get; set; }

    /// <summary>If set to <c>true</c>, indicates that this pickup order is for curbside pickup, not in-store pickup.</summary>
    [JsonProperty("is_curbside_pickup")]
    public bool? IsCurbsidePickup { get; set; }

    /// <summary>Specific details for curbside pickup. These details can only be populated if <c>is_curbside_pickup</c> is set to <c>true</c>.</summary>
    [JsonProperty("curbside_pickup_details")]
    public FulfillmentPickupDetailsCurbsidePickupDetails? CurbsidePickupDetails { get; set; }
}
