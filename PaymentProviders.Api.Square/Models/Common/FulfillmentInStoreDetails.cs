using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Contains the details necessary to fulfill an in-store order.</summary>
public class FulfillmentInStoreDetails
{
    /// <summary>A note to provide additional instructions about the in-store fulfillment displayed in the Square Point of Sale application and set by the API.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }

    /// <summary>Information about the person to receive this in-store fulfillment.</summary>
    [JsonProperty("recipient")]
    public FulfillmentRecipient? Recipient { get; set; }

    /// <summary>The timestamp indicating when the fulfillment was placed. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("placed_at")]
    public string? PlacedAt { get; set; }

    /// <summary>The timestamp indicating when the fulfillment was completed. This field is automatically set when the fulfillment <c>state</c> changes to <c>COMPLETED</c>. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("completed_at")]
    public string? CompletedAt { get; set; }

    /// <summary>The timestamp indicates when the seller started processing the fulfillment. This field is automatically set when the fulfillment <c>state</c> changes to <c>RESERVED</c>. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("in_progress_at")]
    public string? InProgressAt { get; set; }

    /// <summary>The timestamp indicating when the fulfillment was moved to the <c>PREPARED</c> state, which indicates that the fulfillment is ready. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("prepared_at")]
    public string? PreparedAt { get; set; }

    /// <summary>The timestamp indicating when the fulfillment was canceled. This field is automatically set when the fulfillment <c>state</c> changes to <c>CANCELED</c>. The timestamp must be in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("canceled_at")]
    public string? CanceledAt { get; set; }
}
