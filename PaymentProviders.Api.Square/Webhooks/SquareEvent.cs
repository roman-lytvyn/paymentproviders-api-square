using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Webhooks;

/// <summary>An event notification.</summary>
public class SquareEvent
{
	/// <summary>The ID of the target merchant associated with the event.</summary>
	[JsonProperty("merchant_id")]
	public string? MerchantId { get; set; }

	/// <summary>The type of event this represents, such as <c>payment.created</c>.</summary>
	/// <seealso cref="SquareEventType"/>
	[JsonProperty("type")]
	public string? Type { get; set; }

	/// <summary>A unique ID for the event.</summary>
	[JsonProperty("event_id")]
	public string? EventId { get; set; }

	/// <summary>Timestamp of when the event was created, in RFC 3339 format.</summary>
	[JsonProperty("created_at")]
	public string? CreatedAt { get; set; }

	/// <summary>Data associated with the event.</summary>
	[JsonProperty("data")]
	public SquareEventData? Data { get; set; }
}
