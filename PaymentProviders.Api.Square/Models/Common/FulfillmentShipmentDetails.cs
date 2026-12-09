using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Contains the details necessary to fulfill a shipment order.</summary>
public class FulfillmentShipmentDetails
{
    /// <summary>Information about the person to receive this shipment fulfillment.</summary>
    [JsonProperty("recipient")]
    public FulfillmentRecipient? Recipient { get; set; }

    /// <summary>The shipping carrier being used to ship this fulfillment (such as UPS, FedEx, or USPS).</summary>
    [JsonProperty("carrier")]
    public string? Carrier { get; set; }

    /// <summary>A note with additional information for the shipping carrier.</summary>
    [JsonProperty("shipping_note")]
    public string? ShippingNote { get; set; }

    /// <summary>A description of the type of shipping product purchased from the carrier (such as First Class, Priority, or Express).</summary>
    [JsonProperty("shipping_type")]
    public string? ShippingType { get; set; }

    /// <summary>The reference number provided by the carrier to track the shipment's progress.</summary>
    [JsonProperty("tracking_number")]
    public string? TrackingNumber { get; set; }

    /// <summary>A link to the tracking webpage on the carrier's website.</summary>
    [JsonProperty("tracking_url")]
    public string? TrackingUrl { get; set; }

    /// <summary>The timestamp indicating when the shipment was requested. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("placed_at")]
    public string? PlacedAt { get; set; }

    /// <summary>The timestamp indicating when this fulfillment was moved to the <c>RESERVED</c> state, which indicates that preparation of this shipment has begun. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("in_progress_at")]
    public string? InProgressAt { get; set; }

    /// <summary>The timestamp indicating when this fulfillment was moved to the <c>PREPARED</c> state, which indicates that the fulfillment is packaged. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("packaged_at")]
    public string? PackagedAt { get; set; }

    /// <summary>The timestamp indicating when the shipment is expected to be delivered to the shipping carrier. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("expected_shipped_at")]
    public string? ExpectedShippedAt { get; set; }

    /// <summary>The timestamp indicating when this fulfillment was moved to the <c>COMPLETED</c> state, which indicates that the fulfillment has been given to the shipping carrier. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("shipped_at")]
    public string? ShippedAt { get; set; }

    /// <summary>The timestamp indicating the shipment was canceled. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("canceled_at")]
    public string? CanceledAt { get; set; }

    /// <summary>A description of why the shipment was canceled.</summary>
    [JsonProperty("cancel_reason")]
    public string? CancelReason { get; set; }

    /// <summary>The timestamp indicating when the shipment failed to be completed. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("failed_at")]
    public string? FailedAt { get; set; }

    /// <summary>A description of why the shipment failed to be completed.</summary>
    [JsonProperty("failure_reason")]
    public string? FailureReason { get; set; }
}
